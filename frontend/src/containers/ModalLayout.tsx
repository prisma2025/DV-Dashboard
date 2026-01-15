import { MODAL_BODY_TYPES } from '../utils/globalConstantUtil';
import { useSelector, useDispatch } from 'react-redux';
import { closeModal } from '../features/common/modalSlice';
import AddCookingGroupModalBody from '../features/cookingGroups/components/AddCookingGroupModalBody';
import EditCookingGroupModalBody from '../features/cookingGroups/components/EditCookingGroupModalBody'
import ConfirmationModalBody from '../features/common/components/ConfirmationModalBody';
import { useModalContext } from './ModalContext';
import AddDvModalBody from '../features/dvs/components/AddDvModalBody';
import EditDvModalBody from '../features/dvs/components/EditDvModalBody';
import AddUserModalBody from '../features/users/components/AddUserModalBody';
import EditUserModalBody from '../features/users/components/EditUserModalBody';
import AssignRolesModalBody from '../features/users/components/AssignRolesModalBody';
import ShowOrderDetailsModal from '../features/orders/components/ShowOrderDetailsModal';
import ShowStaffOrderDetailsModal from '../features/orders/components/ShowStaffOrderDetailsModal';
import ShowSkillOrderDetailsModal from '../features/orders/components/ShowSkillOrderDetailsModal';

function ModalLayout(){
    const {isOpen, bodyType, size, extraObject, title} = useSelector((state:any) => state.modal)
    const dispatch = useDispatch()
    const { onConfirm } = useModalContext();

    const close = () => {
        dispatch(closeModal());
    };

    return (
        <>
        {/* The button to open modal */}

            {/* Put this part before </body> tag */}
            <div className={`modal ${isOpen ? "modal-open" : ""}`}>
                <div className={`modal-box  ${size === 'lg' ? 'max-w-5xl' : ''}`}>
                    <button className="btn btn-sm btn-circle absolute right-2 top-2" onClick={close}>✕</button>
                    <h3 className="font-semibold text-2xl pb-6 text-center">{title}</h3>

                    {/* Loading modal body according to different modal type */}
                    {
                        {
                                [MODAL_BODY_TYPES.COOKING_GROUP_ADD_NEW] : <AddCookingGroupModalBody closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.COOKING_GROUP_EDIT] : <EditCookingGroupModalBody extraObject={extraObject} closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.CONFIRMATION] : <ConfirmationModalBody extraObject={extraObject} closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.DV_ADD_NEW]: <AddDvModalBody closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.DV_EDIT]: <EditDvModalBody extraObject={extraObject} closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.USER_ADD_NEW]: <AddUserModalBody closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.USER_EDIT]: <EditUserModalBody extraObject={extraObject} closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.USER_ROLES]: <AssignRolesModalBody extraObject={extraObject} closeModal={close} onConfirm={onConfirm} />,
                                [MODAL_BODY_TYPES.ORDER_DETAILS]: <ShowOrderDetailsModal extraObject={extraObject} closeModal={close} />,
                                [MODAL_BODY_TYPES.STAFF_ORDER_DETAILS]: <ShowStaffOrderDetailsModal extraObject={extraObject} closeModal={close} />,
                                [MODAL_BODY_TYPES.SKILL_ORDER_DETAILS]: <ShowSkillOrderDetailsModal extraObject={extraObject} closeModal={close} />,
                                [MODAL_BODY_TYPES.DEFAULT] : <div></div>
                        }[bodyType]
                    }
                </div>
            </div>
        </>
    )
}

export default ModalLayout
