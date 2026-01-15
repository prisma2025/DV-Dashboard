import React, { useState} from 'react'
import {useSearchParams} from 'react-router-dom'
import ErrorText from  '../../components/Typography/ErrorText'
import InputText from '../../components/Input/InputText'
import axios, { AxiosError, AxiosResponse } from 'axios'
import LoginLayout from './components/LoginLayout'
import ResetPasswordRequestDto from '../../types/Auth/ResetPasswordRequestDto'
import LoadingIndicator from '../../components/Loading/LoadingIndicator'

const ForgotPassword: React.FC = () => {
    const [searchParams] = useSearchParams();
    const emailSearchParam = searchParams.get("email");
    const resetCodeSearchParam = searchParams.get("token");

    const INITIAL_RESET_PWD_OBJ: ResetPasswordRequestDto = {
        email : emailSearchParam ?? "",
        newPassword: "",
        newPasswordRepeat: "",
        resetCode: resetCodeSearchParam ?? "",
    }

    const [loading, setLoading] = useState(false);
    const [errorMessage, setErrorMessage] = useState("");
    const [resetObj, setResetObj] = useState<ResetPasswordRequestDto>(INITIAL_RESET_PWD_OBJ);

    const validatePassword = (password: string): boolean => {
        const passwordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%^&*])(?=.{8,})/;
        return passwordRegex.test(password);
    };
    
    const submitForm = (e:React.FormEvent) =>{
        e.preventDefault()
        setErrorMessage("")

        if(resetObj.newPassword.trim() === "")return setErrorMessage("Password is required")
        else if (!validatePassword(resetObj.newPassword.trim())) return setErrorMessage("Password must be at least 8 characters, include an uppercase letter, a lowercase letter, a digit, and a special character.");
        else if(resetObj.newPasswordRepeat.trim() === "")return setErrorMessage("Password repeat is required")
        else if(resetObj.newPassword.trim() !== resetObj.newPasswordRepeat.trim())return setErrorMessage("Password and Password repeat must be equal")
        else{
            setLoading(true)
            axios.post("Auth/ResetPassword", resetObj)
                .then((res:AxiosResponse) => {
                    if(res.status === 200){
                        window.location.href = '/'
                        setLoading(false)
                    }
                })
                .catch((e:AxiosError) => {
                    setLoading(false);
                    setErrorMessage(`Ein Fehler ist aufgetreten: ${e.response?.data as string}`);
                })
        }
    }
    
    const updateFormValue = ({updateType, value}:{updateType:string, value:string}) => {
        setErrorMessage("")
        setResetObj({...resetObj, [updateType] : value})
    }

    return(
        <LoginLayout>
            <h2 className='text-2xl font-semibold mb-2 text-center'>Passwort zurücksetzen</h2>
            <p className='my-8 font-semibold text-center'>Setze ein neues Passwort für deinen Account</p>
            {loading
                ? <LoadingIndicator />
                :<form onSubmit={(e) => submitForm(e)}>
                    <div className="mb-4">
                        <InputText defaultValue={resetObj.newPassword} type="password" updateType="newPassword" containerStyle="mt-4" labelTitle="Passwort" updateFormValue={updateFormValue}/>
                        <InputText defaultValue={resetObj.newPasswordRepeat} type="password" updateType="newPasswordRepeat" containerStyle="mt-4" labelTitle="Passwort wiederholen" updateFormValue={updateFormValue}/>
                    </div>

                    <ErrorText styleClass="mt-12">{errorMessage}</ErrorText>
                    <button type="submit" className={"btn mt-2 w-full btn-primary"}>Neues Passwort speichern</button>
                </form>
            }
        </LoginLayout>
    )
}

export default ForgotPassword
