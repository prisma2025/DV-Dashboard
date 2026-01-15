import React, { useState, useEffect } from "react"
import { useDispatch } from "react-redux"
import InputText from "../../../components/Input/InputText"
import ErrorText from "../../../components/Typography/ErrorText"
import { showNotification } from "../../common/headerSlice"
import { AppDispatch } from "../../../app/store"
import axios, { AxiosResponse } from "axios"
import CookingGroup from "../../../types/CookingGroups/CookingGroup"
import CreateCookingGroupDto from "../../../types/CookingGroups/CreateCookingGroupDto"
import TextAreaInput from "../../../components/Input/TextAreaInput"
import MultiSelect from "../../../components/Input/MultiSelect"
import Diozese from "../../../types/Dioezesanverband/Diozese"
import Bar from "../../../types/Bars/Bar"

const INITIAL_COOKING_GROUP_OBJ: CookingGroup = {
    id : "",
    name : "",
    description: "",
    dioezesanverbands: [],
    barIds: [],
    includeProjektTeamAndHelpers: false,
}

interface AddCookingGroupModalBodyProps{
    closeModal: (e:React.MouseEvent<HTMLElement>) => void
    onConfirm: (() => void) | null
}

const AddCookingGroupModalBody: React.FC<AddCookingGroupModalBodyProps> = ({closeModal, onConfirm}: AddCookingGroupModalBodyProps) => {
    const dispatch = useDispatch<AppDispatch>()
    const [errorMessage, setErrorMessage] = useState("")
    const [cookingGroupObj, setCookingGroupObj] = useState<CookingGroup>(INITIAL_COOKING_GROUP_OBJ)
    const [dioezesanverbands, setDioezesanverbands] = useState<Diozese[]>([])
    const [bars, setBars] = useState<Bar[]>([]);

    useEffect(() => {
        axios.get("/Dvs/")
        .then((response:AxiosResponse<Diozese[]>) => {
            setDioezesanverbands(response.data);
        })
        .catch((error) => {
            setErrorMessage("Failed to fetch Dioezesanverbands");
            console.error(error);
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

    const saveNewCookingGroup = (e:React.MouseEvent<HTMLElement>) => {
        if(cookingGroupObj.name.trim() === "")return setErrorMessage("Name is required!")
        else{
            let newCookingGroupObj:CreateCookingGroupDto = {
                name: cookingGroupObj.name,
                description: cookingGroupObj.description,
                dioezesanverbandIds: cookingGroupObj.dioezesanverbands.map((dv) => dv.id),
                includeProjektTeamAndHelpers: cookingGroupObj.includeProjektTeamAndHelpers,
            }

            axios.post("/CookingGroups", newCookingGroupObj)
            .then((res:AxiosResponse) => {
                if(res.status === 201){
                    dispatch(showNotification({message : "Kochgruppe hinzugefügt!", status : 1}))
                    if(onConfirm)
                        onConfirm()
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

  const handleDioezesanverbandChange = (selectedIds: number[]) => {
    const selectedDioezesanverbands = dioezesanverbands.filter((dv) =>
      selectedIds.includes(dv.id)
    );
    setCookingGroupObj({
      ...cookingGroupObj,
      dioezesanverbands: selectedDioezesanverbands,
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

  return(
        <>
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

export default AddCookingGroupModalBody
