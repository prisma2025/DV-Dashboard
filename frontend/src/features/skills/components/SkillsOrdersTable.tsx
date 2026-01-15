import React from 'react'
import { DocumentTextIcon } from "@heroicons/react/24/outline";
import { openModal } from "../../common/modalSlice";
import { MODAL_BODY_TYPES } from "../../../utils/globalConstantUtil";
import PaginationResult from '../../../types/App/PaginationResult';
import { AppDispatch } from '../../../app/store';
import { useDispatch } from 'react-redux';
import SkillsOrder from '../../../types/Orders/SkillsOrder';
import SkillsPaginationButtons from '../../../components/Pagination/SkillsPaginationButtons';

interface SkillsOrdersTableProps{
    orders: SkillsOrder[]
    ordersData: PaginationResult<SkillsOrder> | undefined
}

const StaffOrdersTable:React.FC<SkillsOrdersTableProps> = ({orders, ordersData}) => {
    const dispatch = useDispatch<AppDispatch>();
   
    const showDetailsModal = (order:SkillsOrder) =>{
        dispatch(
            openModal({
                title: "Details",
                bodyType: MODAL_BODY_TYPES.SKILL_ORDER_DETAILS,
                extraObject: order,
            })
        );
    }

  return (
    <div className="overflow-x-auto w-full">
        <table className="table w-full mb-20">
            <thead>
                <tr>
                    <th>Name</th>
                    <th>Diözesanverband</th>
                    <th>Angegebener Skill</th>
                    <th>Zeitslot</th>
                    <th>Wunsch-Ort</th>
                    <th>Weiterer Skill</th>
                    <th>Details</th>
                </tr>
            </thead>
            <tbody>
                {orders.map((d, k) => (
                    <tr key={k}>
                        <td>{d.name}</td>
                        <td>{d.dioezesanverbandName}</td>
                        <td>{d.mySkillIs}</td>
                        <td>{d.skillTimeslot}</td>
                        <td>{d.skillPlace}</td>
                        <td>{d.anotherSkill ? "Ja" : ""}</td>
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
            <SkillsPaginationButtons data={ordersData} />
        </div>
    </div>
  )
}

export default StaffOrdersTable
