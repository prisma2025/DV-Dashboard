import React, { useState } from "react"
import { useDispatch } from "react-redux"
import InputText from '../../../components/Input/InputText'
import ErrorText from '../../../components/Typography/ErrorText'
import { showNotification } from "../../common/headerSlice"
import { AppDispatch } from "../../../app/store"
import InputNumber from "../../../components/Input/InputNumber"
import axios, { AxiosResponse } from "axios"
import EditDvDto from "../../../types/Dioezesanverband/EditDvDto"

interface EditDvModalBodyProps{
    extraObject: EditDvDto
    closeModal: (e:React.MouseEvent<HTMLElement>) => void
    onConfirm: (() => void)|null
}

const EditDvModalBody: React.FC<EditDvModalBodyProps> = ({extraObject, closeModal, onConfirm}: EditDvModalBodyProps) => {
    const dispatch = useDispatch<AppDispatch>()
    const [errorMessage, setErrorMessage] = useState("")
    const [dvObj, setDvObj] = useState<EditDvDto>(extraObject)

    const saveDv = (e:React.MouseEvent<HTMLElement>) => {
        if(dvObj.name.trim() === "")return setErrorMessage("DV name is required!")
        else if(dvObj.id === 0)return setErrorMessage("Id is required!")
        else{
            let editDvObj = {
                "id": dvObj.id,
                "name": dvObj.name
            }

            axios.put(`/Dvs/${editDvObj.id}`, {name: dvObj.name})
            .then((res:AxiosResponse) => {
                if(res.status === 204){
                    dispatch(showNotification({message : "DV gespeichert!", status : 1}))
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

    const updateFormValue = ({updateType, value}: {updateType:string, value: string|number}) => {
        setErrorMessage("")
        setDvObj({...dvObj, [updateType] : value})
    }

    return(
        <>
            <InputNumber defaultValue={dvObj.id} updateType="id" containerStyle="mt-4" labelTitle="Id" updateFormValue={updateFormValue} disabled={true} />
            <InputText type="text" defaultValue={dvObj.name} updateType="name" containerStyle="mt-4" labelTitle="Name" updateFormValue={updateFormValue}/>
            <ErrorText styleClass="mt-16">{errorMessage}</ErrorText>
            <div className="modal-action">
                <button  className="btn btn-ghost" onClick={closeModal}>Cancel</button>
                <button  className="btn btn-primary px-6" onClick={saveDv}>Save</button>
            </div>
        </>
    )
}

export default EditDvModalBody