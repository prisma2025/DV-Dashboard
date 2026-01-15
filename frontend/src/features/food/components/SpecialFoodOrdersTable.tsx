import React, { useEffect, useState } from 'react'
import PaginationButtons from '../../../components/Pagination/PaginationButtons';
import axios, { AxiosError, AxiosResponse } from 'axios';
import PaginationResult from '../../../types/App/PaginationResult';
import Order from '../../../types/Orders/Order';
import { useSearchParams } from 'react-router-dom';
import { useDispatch } from 'react-redux';
import { AppDispatch } from '../../../app/store';
import { DocumentTextIcon } from '@heroicons/react/24/outline';
import { openModal } from '../../common/modalSlice';
import { MODAL_BODY_TYPES } from '../../../utils/globalConstantUtil';

const SpecialFoodOrdersTable: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [ordersData, setOrdersData] = useState<PaginationResult<Order>>();
    const [orders, setOrders] = useState<Order[]>([]);
    const [searchParams] = useSearchParams();

    const skip = searchParams.get("skip") ?? "0";
    const top = searchParams.get("top") ?? "20";

    useEffect(() => {
        axios
            .get(`/FoodStats/OrdersWithSpecialFood?skip=${skip}&top=${top}`)
            .then((res: AxiosResponse<PaginationResult<Order>>) => {
                setOrdersData(res.data);
                setOrders(res.data.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, [dispatch, skip, top]);

    const showDetailsModal = (order:Order) =>{
        dispatch(
            openModal({
                title: "Details",
                bodyType: MODAL_BODY_TYPES.ORDER_DETAILS,
                extraObject: order,
            })
        );
    }

    const renderGroup = (order:Order) => {
        switch(order.item){
            case 1:     // TN
            case 23:    // DV-Helfer
            case 44:    // Kind
                return order.dioezesanverbandName;
            case 45:
            case 5:
                return "Projekthelfer/ -team";
            case 20:
                return order.barName;  
        }
    }

    return (
    <>
        <table className="table w-full mb-20">
            <thead>
                <tr>
                    <th>Name</th>
                    <th>Gruppierung</th>
                    <th>Ernährung</th>
                    <th>Allergien</th>
                    <th>Speisegebote</th>
                    <th>Möchte kontaktiert werden</th>
                    <th>Details</th>
                </tr>
            </thead>
            <tbody>
                {orders.map((d, k) => (
                    <tr key={k}>
                        <td>{d.name}</td>
                        <td>{renderGroup(d)}</td>
                        <td>{d.foodType}</td>
                        <td>{d.allergies.join(", ").trim()} {d.allergiesOthers}</td>
                        <td>{d.dietaryRule === "nein" ? "" : d.dietaryRule}</td>
                        <td>{d.toBeContactedForFoodReasons ? "Ja" : ""}</td>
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
    </>
  )
}

export default SpecialFoodOrdersTable;
