import React, { useState, useEffect } from "react"
import { useDispatch } from "react-redux"
import InputText from '../../../components/Input/InputText'
import ErrorText from '../../../components/Typography/ErrorText'
import { showNotification } from "../../common/headerSlice"
import { AppDispatch } from "../../../app/store"
import axios, { AxiosResponse } from "axios"
import EditCookingGroupDto from "../../../types/CookingGroups/EditCookingGroupDto"
import CookingGroup from "../../../types/CookingGroups/CookingGroup"
import MultiSelect from "../../../components/Input/MultiSelect"
import Diozese from "../../../types/Dioezesanverband/Diozese"
import TextAreaInput from "../../../components/Input/TextAreaInput"
import Bar from "../../../types/Bars/Bar"

interface EditCookingGroupModalBodyProps{
    extraObject: CookingGroup
    closeModal: (e:React.MouseEvent<HTMLElement>) => void
    onConfirm: (() => void)|null
}

const EditCookingGroupModalBody: React.FC<EditCookingGroupModalBodyProps> = ({extraObject, closeModal, onConfirm}: EditCookingGroupModalBodyProps) => {
    const dispatch = useDispatch<AppDispatch>()
    const [errorMessage, setErrorMessage] = useState("")
    const [dioezesanverbands, setDioezesanverbands] = useState<Diozese[]>([])
    const [cookingGroupObj, setCookingGroupObj] = useState<CookingGroup>(extraObject)
    const [bars, setBars] = useState<Bar[]>([]);

    useEffect(() => {
        axios.get("/Dvs/")
        .then((response: AxiosResponse) => {
            setDioezesanverbands(response.data);
        })
        .catch(() => {
            setErrorMessage("Failed to load dioezesanverbands");
        });

        axios.get("/Bars/")
        .then((response:AxiosResponse<Bar[]>) => {
            setBars(response.data);
        })
        .catch((error) => {
            setErrorMessage("Failed to fetch Bars");
            console.error(error);
        })
    }, []);

    const handleDioezesanverbandChange = (selectedIds: number[]) => {
        const selectedItems = dioezesanverbands.filter((dv) => selectedIds.includes(dv.id));
        setCookingGroupObj({
            ...cookingGroupObj,
            dioezesanverbands: selectedItems,
        });
    };

    const handleBarsChange = (selectedIds: number[]) => {
      const selectedBars = bars.filter((bar) =>
        selectedIds.includes(bar.id)
      );
      setCookingGroupObj({
        ...cookingGroupObj,
        barIds: selectedBars.map(bar => bar.id),
      });
    };  

    const saveNewCookingGroup = (e:React.MouseEvent<HTMLElement>) => {
        if(cookingGroupObj.name.trim() === "")return setErrorMessage("Name is required!")
        else if(cookingGroupObj.id === "")return setErrorMessage("Id is required!")
        else{
            let editCookingGroupObj:EditCookingGroupDto = {
                id: cookingGroupObj.id,
                name: cookingGroupObj.name,
                description: cookingGroupObj.description,
                dioezesanverbandIds: cookingGroupObj.dioezesanverbands.map((dv) => dv.id),
                barIds: cookingGroupObj.barIds,
                includeProjektTeamAndHelpers: cookingGroupObj.includeProjektTeamAndHelpers,
            }

        axios.put(`/CookingGroups/${editCookingGroupObj.id}`, {
                name: cookingGroupObj.name,
                dioezesanverbandIds: cookingGroupObj.dioezesanverbands.map(dv => dv.id),
                description: cookingGroupObj.description,
                barIds: cookingGroupObj.barIds,
                includeProjektTeamAndHelpers: cookingGroupObj.includeProjektTeamAndHelpers,
            })
            .then((res:AxiosResponse) => {
                if(res.status === 204){
                    dispatch(showNotification({message : "Kochgruppe gespeichert!", status : 1}))
                    if(onConfirm) onConfirm()
                    closeModal(e)
                }else{
                    setErrorMessage("Something went wrong. Please try again later");
                }
            }).catch(() => {
                setErrorMessage("Something went wrong");
            })
        }
    }

    const updateFormValue = ({updateType, value}: {updateType:string, value: string|number|boolean}) => {
        setErrorMessage("")
        setCookingGroupObj({...cookingGroupObj, [updateType] : value})
    }

    return(
        <>
            <InputText defaultValue={cookingGroupObj.id} updateType="id" containerStyle="mt-4" labelTitle="Id" updateFormValue={updateFormValue} disabled={true} />
            <InputText type="text" defaultValue={cookingGroupObj.name} updateType="name" containerStyle="mt-4" labelTitle="Name" updateFormValue={updateFormValue}/>
            <TextAreaInput defaultValue={cookingGroupObj.description} containerStyle="mt-4" labelTitle="Description" updateType="description" updateFormValue={updateFormValue}/>
            <MultiSelect label="Dioezesanverbands" options={dioezesanverbands} selectedValues={cookingGroupObj.dioezesanverbands.map((dv) => dv.id)} onChange={handleDioezesanverbandChange} />
            <MultiSelect label="BarIds" options={bars} selectedValues={cookingGroupObj.barIds == null ? [] : cookingGroupObj.barIds} onChange={handleBarsChange} />
            <div className="mt-4 flex items-center">
                <input type="checkbox" id="includeProjektTeamAndHelpers" checked={cookingGroupObj.includeProjektTeamAndHelpers} onChange={(e) => updateFormValue({ updateType: "includeProjektTeamAndHelpers", value: e.target.checked })} className="mr-2" />
                <label htmlFor="includeProjektTeamAndHelpers">Include Project Team and Helpers</label>
            </div>
            <ErrorText styleClass="mt-16">{errorMessage}</ErrorText>
            <div className="modal-action">
                <button  className="btn btn-ghost" onClick={closeModal}>Cancel</button>
                <button  className="btn btn-primary px-6" onClick={saveNewCookingGroup}>Save</button>
            </div>
        </>
    )
}

export default EditCookingGroupModalBody
