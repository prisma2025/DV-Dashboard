import {useState} from 'react'
import {useSearchParams} from 'react-router-dom'
import ErrorText from  '../../components/Typography/ErrorText'
import InputText from '../../components/Input/InputText'
import LoginLayout from './components/LoginLayout'
import ConfirmEmailRequestDto from '../../types/Auth/ConfirmEmailRequestDto'
import axios, { AxiosError, AxiosResponse } from 'axios'
import LoadingIndicator from '../../components/Loading/LoadingIndicator'

const ConfirmEmail: React.FC = () => {
    const [searchParams] = useSearchParams();
    const emailSearchParam = searchParams.get("email");
    const confirmationTokenSearchParam = searchParams.get("token");

    const INITIAL_CONFIRM_EMAIL_OBJ:ConfirmEmailRequestDto = {
        email : emailSearchParam ?? "",
        token: confirmationTokenSearchParam ?? "",
        password : "",
        passwordRepeat : ""
    }

    const [loading, setLoading] = useState(false)
    const [errorMessage, setErrorMessage] = useState("")
    const [confirmEmailObj, setConfirmEmailObj] = useState<ConfirmEmailRequestDto>(INITIAL_CONFIRM_EMAIL_OBJ)
    
    const validatePassword = (password: string): boolean => {
        const passwordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%^&*])(?=.{8,})/;
        return passwordRegex.test(password);
    };

    const submitForm = (e:React.FormEvent) =>{
        e.preventDefault()
        setErrorMessage("")

        if(confirmEmailObj.token.trim() === "")return setErrorMessage("Your link may not be valid. Please contact the administrator")
        if(confirmEmailObj.email.trim() === "")return setErrorMessage("Your link may not be valid. Please contact the administrator")
        if(confirmEmailObj.password.trim() === "")return setErrorMessage("Password is required")
        else if (!validatePassword(confirmEmailObj.password.trim())) return setErrorMessage("Password must be at least 8 characters, include an uppercase letter, a lowercase letter, a digit, and a special character.");
        else if(confirmEmailObj.passwordRepeat.trim() === "")return setErrorMessage("Password repeat is required")
        else if(confirmEmailObj.password.trim() !== confirmEmailObj.passwordRepeat.trim())return setErrorMessage("Password and Password repeat must be equal")
            else{
                setLoading(true)
                axios.post("Auth/Confirm", confirmEmailObj)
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

    const updateFormValue = ({updateType, value}: {updateType:string, value:string}) => {
        setErrorMessage("")
        setConfirmEmailObj({...confirmEmailObj, [updateType] : value})
    }

    return(
        <LoginLayout>
            <h2 className='text-2xl font-semibold mb-2 text-center'>Account aktivieren</h2>

            {loading 
                ? <LoadingIndicator />
                :<form onSubmit={(e) => submitForm(e)}>
                    <div className="mb-4">
                        <InputText defaultValue={confirmEmailObj.password} type="password" updateType="password" containerStyle="mt-4" labelTitle="Passwort" updateFormValue={updateFormValue}/>
                        <InputText defaultValue={confirmEmailObj.passwordRepeat} type="password" updateType="passwordRepeat" containerStyle="mt-4" labelTitle="Passwort wiederholen" updateFormValue={updateFormValue}/>
                    </div>

                    <ErrorText styleClass="mt-8">{errorMessage}</ErrorText>
                    <button type="submit" className={"btn mt-2 w-full btn-primary"}>Account aktivieren</button>
                </form>
            }
        </LoginLayout>
    )
}

export default ConfirmEmail
