import {useState} from 'react'
import {Link} from 'react-router-dom'
import LoginLayout from './components/LoginLayout'
import ErrorText from  '../../components/Typography/ErrorText'
import InputText from '../../components/Input/InputText'
import LoginRequestDto from '../../types/Auth/LoginRequestDto'
import axios, { AxiosError, AxiosResponse } from 'axios'
import LoginResponseDto from '../../types/Auth/LoginResponseDto'
import LoadingIndicator from '../../components/Loading/LoadingIndicator'

const Login:React.FC = () => {
    const INITIAL_LOGIN_OBJ:LoginRequestDto = {
        password : "",
        emailId : ""
    }

    const [loading, setLoading] = useState(false)
    const [errorMessage, setErrorMessage] = useState("")
    const [loginObj, setLoginObj] = useState<LoginRequestDto>(INITIAL_LOGIN_OBJ)

    const submitForm = (e:React.FormEvent) =>{
        e.preventDefault();
        setErrorMessage("");

        if(loginObj.emailId.trim() === "")return setErrorMessage("Email is required! (use any value)");
        if(loginObj.password.trim() === "")return setErrorMessage("Password is required! (use any value)");
        else{
            setLoading(true)
            axios.post('/Auth/Login', {
                email: loginObj.emailId,
                password: loginObj.password,
            }).then((res:AxiosResponse<LoginResponseDto>) => {
                if(res.status === 200){
                    localStorage.setItem("token", res.data.token);
                    localStorage.setItem("refreshToken", res.data.refreshToken);

                    setLoading(false);
                    window.location.href = '/';
                }else{
                    setErrorMessage("Something went wrong. Please try again later");
                    setLoading(false);
                }
            }).catch((e:AxiosError) => {
                if(e.status === 400){
                    setErrorMessage("Wrong E-Mail or Password. Please try again");
                    setLoading(false);
                }else{
                    setErrorMessage("Something went wrong. Please try again later");
                    setLoading(false);
                }
            })
        }
    }

    const updateFormValue = ({updateType, value} : {updateType:string, value:string}) => {
        setErrorMessage("")
        setLoginObj({...loginObj, [updateType] : value})
    }

    return(
        <LoginLayout>
            <h2 className='text-2xl font-semibold mb-2 text-center'>Login</h2>
            {loading 
                ? <LoadingIndicator />
                : <form onSubmit={(e:React.FormEvent) => submitForm(e)}>
                    <div className="mb-4">
                        <InputText type="emailId" defaultValue={loginObj.emailId} updateType="emailId" containerStyle="mt-4" labelTitle="Email" updateFormValue={updateFormValue}/>
                        <InputText defaultValue={loginObj.password} type="password" updateType="password" containerStyle="mt-4" labelTitle="Password" updateFormValue={updateFormValue}/>
                    </div>
                    <div className='text-right text-primary'>
                        <Link to="/forgot-password">
                            <span className="text-sm  inline-block  hover:text-primary hover:underline hover:cursor-pointer transition duration-200">Passwort vergessen?</span>
                        </Link>
                    </div>
                    <ErrorText styleClass="mt-8">{errorMessage}</ErrorText>
                    <button type="submit" className={"btn mt-2 w-full btn-primary"}>Login</button>
                </form>
            }
        </LoginLayout>
    )
}

export default Login