import React, { useState } from "react"
import { useDispatch } from "react-redux"
import InputText from '../../../components/Input/InputText'
import ErrorText from '../../../components/Typography/ErrorText'
import { showNotification } from "../../common/headerSlice"
import { AppDispatch } from "../../../app/store"
import axios, { AxiosError, AxiosResponse } from "axios"
import EditUserDto from "../../../types/User/EditUserDto"

interface EditUserModalBodyProps{
    extraObject: EditUserDto
    closeModal: (e:React.MouseEvent<HTMLElement>) => void
    onConfirm: (() => void)|null
}

const EditUserModalBody: React.FC<EditUserModalBodyProps> = ({extraObject, closeModal, onConfirm}: EditUserModalBodyProps) => {
    const dispatch = useDispatch<AppDispatch>()
    const [errorMessage, setErrorMessage] = useState("")
    const [userObj, setUserObj] = useState<EditUserDto>(extraObject)

    const saveUser = (e:React.MouseEvent<HTMLElement>) => {
        if(userObj.name.trim() === "")return setErrorMessage("User name is required!")
        else if(userObj.id === "")return setErrorMessage("Id is required!")
        else{
            let editUserObj = {
                "name": userObj.name,
                "email": userObj.email
            }

            axios.put(`/Users/${userObj.id}`, editUserObj)
            .then((res:AxiosResponse) => {
                if(res.status === 204){
                    dispatch(showNotification({message : "User gespeichert!", status : 1}))
                    if(onConfirm) onConfirm()
                    closeModal(e)
                }else{
                    setErrorMessage("Something went wrong. Please try again later");
                }
            }).catch((e:AxiosError) => {
                setErrorMessage(`Ein Fehler ist aufgetreten: ${e.response?.data as string}`);
            })
        }
    }

    const updateFormValue = ({updateType, value}: {updateType:string, value: string|number}) => {
        setErrorMessage("")
        setUserObj({...userObj, [updateType] : value})
    }

    return(
        <>
            <InputText type="text" defaultValue={userObj.id} updateType="id" containerStyle="mt-4" labelTitle="Id" updateFormValue={updateFormValue} disabled={true} />
            <InputText type="text" defaultValue={userObj.name} updateType="name" containerStyle="mt-4" labelTitle="Name" updateFormValue={updateFormValue}/>
            <InputText type="email" defaultValue={userObj.email} updateType="email" containerStyle="mt-4" labelTitle="E-Mail" updateFormValue={updateFormValue}/>
            <ErrorText styleClass="mt-16">{errorMessage}</ErrorText>
            <div className="modal-action">
                <button  className="btn btn-ghost" onClick={closeModal}>Cancel</button>
                <button  className="btn btn-primary px-6" onClick={saveUser}>Save</button>
            </div>
        </>
    )
}

export default EditUserModalBody