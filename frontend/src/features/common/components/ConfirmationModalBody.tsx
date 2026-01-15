import {useDispatch} from 'react-redux'
import { CONFIRMATION_MODAL_CLOSE_TYPES } from '../../../utils/globalConstantUtil'
import { showNotification } from '../headerSlice'
import axios, { AxiosError, AxiosResponse } from 'axios'

interface ConfirmationModalExtraObject{
    message: string, 
    type:string,
    index:number
}

interface ConfirmationModalBodyProps {
    extraObject: ConfirmationModalExtraObject,
    closeModal: (e:React.MouseEvent<HTMLElement>) => void
    onConfirm: (() => void)|null
}

const ConfirmationModalBody: React.FC<ConfirmationModalBodyProps> = ({ extraObject, closeModal, onConfirm}:ConfirmationModalBodyProps) => {
    const dispatch = useDispatch()

    const { message, type, index} = extraObject

    const proceedWithYes = async(e: React.MouseEvent<HTMLElement>) => {        
        if(type === CONFIRMATION_MODAL_CLOSE_TYPES.DV_DELETE){
            axios.delete(`Dvs/${index}`)
            .then((res:AxiosResponse) => {
                if(res.status === 204){
                    dispatch(showNotification({message : "DV Deleted!", status : 1}))
                    if(onConfirm){
                        onConfirm();
                    }
                }
            })
            .catch((e:AxiosError) => {
                dispatch(showNotification({message: e.message, status: 0}));
            })
        }else if(type === CONFIRMATION_MODAL_CLOSE_TYPES.USER_DELETE){
            axios.delete(`Users/${index}`)
            .then((res:AxiosResponse) => {
                if(res.status === 204){
                    dispatch(showNotification({message : "User Deleted!", status : 1}))
                    if(onConfirm){
                        onConfirm();
                    }
                }
            })
            .catch((e:AxiosError) => {
                dispatch(showNotification({message: e.message, status: 0}));
            })
        }else if(type === CONFIRMATION_MODAL_CLOSE_TYPES.USER_RESEND_INVITATION){
            axios.post(`Users/${index}/resendConfirmation`)
            .then((res:AxiosResponse) => {
                if(res.status === 200){
                    dispatch(showNotification({message : "Mail Sent!", status : 1}))
                    if(onConfirm){
                        onConfirm();
                    }
                }
            })
            .catch((e:AxiosError) => {
                dispatch(showNotification({message: e.message, status: 0}));
            })
        }else if(type === CONFIRMATION_MODAL_CLOSE_TYPES.COOKING_GROUP_DELETE){
            axios.delete(`CookingGroups/${index}`)
            .then((res:AxiosResponse) => {
                if(res.status === 204){
                    dispatch(showNotification({message : "Cooking group Deleted!", status : 1}))
                    if(onConfirm){
                        onConfirm();
                    }
                }
            })
            .catch((e:AxiosError) => {
                dispatch(showNotification({message: e.message, status: 0}));
            })
        }

        closeModal(e)
    }

    return(
        <> 
            <p className=' text-xl mt-8 text-center'>
                {message}
            </p>

            <div className="modal-action mt-12">     
                    <button className="btn btn-outline   " onClick={closeModal}>Cancel</button>
                    <button className="btn btn-primary w-36" onClick={proceedWithYes}>Yes</button> 
            </div>
        </>
    )
}

export default ConfirmationModalBody