import React, {useState} from 'react'
import {Link} from 'react-router-dom'
import LoginLayout from './components/LoginLayout'
import ErrorText from  '../../components/Typography/ErrorText'
import InputText from '../../components/Input/InputText'
import CheckCircleIcon  from '@heroicons/react/24/solid/CheckCircleIcon'
import ForgotPasswordRequestDto from '../../types/Auth/ForgotPasswordRequestDto'
import axios, { AxiosError, AxiosResponse } from 'axios'
import LoadingIndicator from '../../components/Loading/LoadingIndicator'

const ForgotPassword: React.FC = () => {
    const INITIAL_USER_OBJ: ForgotPasswordRequestDto = {
        email : ""
    }

    const [loading, setLoading] = useState(false)
    const [errorMessage, setErrorMessage] = useState("")
    const [linkSent, setLinkSent] = useState(false)
    const [userObj, setUserObj] = useState<ForgotPasswordRequestDto>(INITIAL_USER_OBJ)

    const submitForm = (e:React.FormEvent) =>{
        e.preventDefault()
        setErrorMessage("")

        if(userObj.email.trim() === "")return setErrorMessage("Email is required")
        else{
            setLoading(true)
            axios.post("Auth/ForgotPassword", userObj)
                .then((res:AxiosResponse) => {
                    if(res.status === 200){
                        setLoading(false)
                        setLinkSent(true)
                    }
                })
                .catch((e:AxiosError) => {
                    setLoading(false);
                    setLinkSent(false);
                    setErrorMessage(`Ein Fehler ist aufgetreten: ${e.response?.data as string}`);
                })
        }
    }
    
    const updateFormValue = ({updateType, value}:{updateType:string, value:string}) => {
        setErrorMessage("")
        setUserObj({...userObj, [updateType] : value})
    }

    return(
        <LoginLayout>
            <h2 className='text-2xl font-semibold mb-2 text-center'>Passwort vergessen</h2>
            {linkSent && 
                <>
                    <div className='text-center mt-8'><CheckCircleIcon className='inline-block w-32 text-success'/></div>
                    <p className='my-4 text-xl font-bold text-center'>Link zum Zurücksetzen verschickt</p>
                    <p className='mt-4 mb-8 font-semibold text-center'>Prüfe dein Postfach, um dein Passwort zurückzusetzen</p>
                    <div className='text-center mt-4'><Link to="/login"><button className="btn btn-block btn-primary ">Login</button></Link></div>
                </>
            }
            {!linkSent && 
                <>
                    <p className='my-8 font-semibold text-center'>Wir schicken Dir einen Link zum Zurücksetzen deines Passworts an deine E-Mail-Adresse</p>
                    {loading 
                        ? <LoadingIndicator />
                        : <form onSubmit={(e) => submitForm(e)}>
                            <div className="mb-4">
                                <InputText type="email" defaultValue={userObj.email} updateType="email" containerStyle="mt-4" labelTitle="E-Mail" updateFormValue={updateFormValue}/>
                            </div>

                            <ErrorText styleClass="mt-12">{errorMessage}</ErrorText>
                            <button type="submit" className={"btn mt-2 w-full btn-primary"}>Passwort zurücksetzen</button>
                        </form>
                    }
                </>
            }
        </LoginLayout>
    )
}

export default ForgotPassword