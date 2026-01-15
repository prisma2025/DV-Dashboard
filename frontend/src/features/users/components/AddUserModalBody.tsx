import React, { useState } from "react"
import { useDispatch } from "react-redux"
import InputText from '../../../components/Input/InputText'
import ErrorText from '../../../components/Typography/ErrorText'
import { showNotification } from "../../common/headerSlice"
import { AppDispatch } from "../../../app/store"
import axios, { AxiosResponse } from "axios"
import CreateUserDto from "../../../types/User/CreateUserDto"

const INITIAL_USER_OBJ:CreateUserDto = {
    name : "",
    email: "",
}

interface AddUserModalBodyProps{
    closeModal: (e:React.MouseEvent<HTMLElement>) => void
    onConfirm: (() => void)|null
}

const AddUserModalBody: React.FC<AddUserModalBodyProps> = ({closeModal, onConfirm}: AddUserModalBodyProps) => {
    const dispatch = useDispatch<AppDispatch>()
    const [errorMessage, setErrorMessage] = useState("")
    const [userObj, setUserObj] = useState<CreateUserDto>(INITIAL_USER_OBJ)

    const saveNewUser = (e:React.MouseEvent<HTMLElement>) => {
        if(userObj.name.trim() === "")return setErrorMessage("User name is required!")
        else if(userObj.email === "")return setErrorMessage("Email is required!")
        else{
            let newEmailObj = {
                "email": userObj.email,
                "name": userObj.name
            }

            axios.post("/Users", newEmailObj)
            .then((res:AxiosResponse) => {
                if(res.status === 204){
                    dispatch(showNotification({message : "User hinzugefügt!", status : 1}))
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
        setUserObj({...userObj, [updateType] : value})
    }

    return(
        <>
            <InputText type="text" defaultValue={userObj.name} updateType="name" containerStyle="mt-4" labelTitle="Name" updateFormValue={updateFormValue}/>
            <InputText type="email" defaultValue={userObj.email} updateType="email" containerStyle="mt-4" labelTitle="E-Mail" updateFormValue={updateFormValue}/>
            <ErrorText styleClass="mt-16">{errorMessage}</ErrorText>
            <div className="modal-action">
                <button  className="btn btn-ghost" onClick={closeModal}>Cancel</button>
                <button  className="btn btn-primary px-6" onClick={saveNewUser}>Save</button>
            </div>
        </>
    )
}

export default AddUserModalBody