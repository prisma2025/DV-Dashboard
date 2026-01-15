import React from 'react'
import Order from '../../../types/Orders/Order';
import PaginationButtons from "../../../components/Pagination/PaginationButtons";
import { DocumentTextIcon } from "@heroicons/react/24/outline";
import { openModal } from "../../common/modalSlice";
import { MODAL_BODY_TYPES } from "../../../utils/globalConstantUtil";
import PaginationResult from '../../../types/App/PaginationResult';
import { AppDispatch } from '../../../app/store';
import { useDispatch } from 'react-redux';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faSquareCheck, faRectangleXmark } from '@fortawesome/free-regular-svg-icons';

interface OrdersTableProps{
    orders: Order[]
    ordersData: PaginationResult<Order> | undefined
}

const OrdersTable:React.FC<OrdersTableProps> = ({orders, ordersData}) => {
    const dispatch = useDispatch<AppDispatch>();

    const getItemNameForId = (itemId:number) => {
        switch(itemId){
            case 1:
                return "Teilnehmer*in";
            case 23:
                return "Diözesanhelfer*in";
            case 5:
                return "Projekthelfer*in";
            case 20:
                return "Bar-/Café-Helfer*in";
            case 45:
                return "Projekt-Team";
            case 46:
                return "Auf- und Abbau-Helfer*in";
            case 21:
                return "Gast (m. Übernachtung)";
            case 22:
                return "Gast (o. Übernachtung)";
            case 44:
                return "Kind";
            default:
                return "Sonstige";
        }
    }
    
    const showDetailsModal = (order:Order) =>{
        dispatch(
            openModal({
                title: "Details",
                bodyType: MODAL_BODY_TYPES.ORDER_DETAILS,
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
                    <th>Anmeldungsart</th>
                    <th>Gruppierung</th>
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
                        <td>{getItemNameForId(d.item)} </td>
                        <td>{d.group === "" ? d.groupOther:d.group}</td>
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

export default OrdersTable
