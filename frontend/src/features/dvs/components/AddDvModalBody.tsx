import React, { useState } from "react"
import { useDispatch } from "react-redux"
import InputText from '../../../components/Input/InputText'
import ErrorText from '../../../components/Typography/ErrorText'
import { showNotification } from "../../common/headerSlice"
import CreateDvDto from "../../../types/Dioezesanverband/CreateDvDto"
import { AppDispatch } from "../../../app/store"
import InputNumber from "../../../components/Input/InputNumber"
import axios, { AxiosResponse } from "axios"

const INITIAL_DV_OBJ = {
    id : 0,
    name : ""
}

interface AddDvModalBodyProps{
    closeModal: (e:React.MouseEvent<HTMLElement>) => void
    onConfirm: (() => void) | null
}

const AddDvModalBody: React.FC<AddDvModalBodyProps> = ({closeModal, onConfirm}: AddDvModalBodyProps) => {
    const dispatch = useDispatch<AppDispatch>()
    const [errorMessage, setErrorMessage] = useState("")
    const [dvObj, setDvObj] = useState<CreateDvDto>(INITIAL_DV_OBJ)

    const saveNewDv = (e:React.MouseEvent<HTMLElement>) => {
        if(dvObj.name.trim() === "")return setErrorMessage("DV name is required!")
        else if(dvObj.id === 0)return setErrorMessage("Id is required!")
        else{
            let newDvObj = {
                "id": dvObj.id,
                "name": dvObj.name
            }

            axios.post("/Dvs", newDvObj)
            .then((res:AxiosResponse) => {
                if(res.status === 201){
                    dispatch(showNotification({message : "DV hinzugefügt!", status : 1}))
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

    const updateFormValue = ({updateType, value}: {updateType:string, value: string|number}) => {
        setErrorMessage("")
        setDvObj({...dvObj, [updateType] : value})
    }

    return(
        <>
            <InputNumber defaultValue={dvObj.id} updateType="id" containerStyle="mt-4" labelTitle="Id" updateFormValue={updateFormValue}/>
            <InputText type="text" defaultValue={dvObj.name} updateType="name" containerStyle="mt-4" labelTitle="Name" updateFormValue={updateFormValue}/>
            <ErrorText styleClass="mt-16">{errorMessage}</ErrorText>
            <div className="modal-action">
                <button  className="btn btn-ghost" onClick={closeModal}>Cancel</button>
                <button  className="btn btn-primary px-6" onClick={saveNewDv}>Save</button>
            </div>
        </>
    )
}

export default AddDvModalBody