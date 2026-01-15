import React from 'react'
import PaginationButtons from "../../../components/Pagination/PaginationButtons";
import { DocumentTextIcon } from "@heroicons/react/24/outline";
import { openModal } from "../../common/modalSlice";
import { MODAL_BODY_TYPES } from "../../../utils/globalConstantUtil";
import PaginationResult from '../../../types/App/PaginationResult';
import { AppDispatch } from '../../../app/store';
import { useDispatch } from 'react-redux';
import StaffOrder from '../../../types/Orders/StaffOrder';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faSquareCheck, faRectangleXmark } from '@fortawesome/free-regular-svg-icons';

interface StaffOrdersTableProps{
    orders: StaffOrder[]
    ordersData: PaginationResult<StaffOrder> | undefined
}

const StaffOrdersTable:React.FC<StaffOrdersTableProps> = ({orders, ordersData}) => {
    const dispatch = useDispatch<AppDispatch>();
   
    const showDetailsModal = (order:StaffOrder) =>{
        dispatch(
            openModal({
                title: "Details",
                bodyType: MODAL_BODY_TYPES.STAFF_ORDER_DETAILS,
                extraObject: order,
            })
        );
    }

  return (
    <div className="overflow-x-auto w-full">
        <table className="table w-full mb-20">
            <thead>
                <tr>
                    <th>Anwesend</th>
                    <th>Name</th>
                    <th>E-Mail</th>
                    <th>Aufgabe</th>
                    <th>Aufgabe sonst.</th>
                    <th>Details</th>
                </tr>
            </thead>
            <tbody>
                {orders.map((d, k) => (
                    <tr key={k}>
                        <td className={d.isCheckedIn ? "text-success" : ""}>{d.isCheckedIn ? 
                            <FontAwesomeIcon icon={faSquareCheck} size='xl' /> : <FontAwesomeIcon icon={faRectangleXmark} size='xl' /> }
                        </td>
                        <td>{d.name}</td>
                        <td>{d.email}</td>
                        <td>{d.workingGroup == null ? d.assignedTask : d.workingGroup}</td>
                        <td>{d.assignedTaskOther}</td>
                        <td>
                            <button 
                                className="btn btn-ghost w-full text-left"
                                onClick={() => {
                                    showDetailsModal(d);
                                }}>
                                <DocumentTextIcon className="w-5" />
                                Details
                            </button>
                        </td>
                    </tr>
                ))}
            </tbody>
        </table>
        <div className="mt-5 flex justify-end">
            <PaginationButtons data={ordersData} />
        </div>
    </div>
  )
}

export default StaffOrdersTable
