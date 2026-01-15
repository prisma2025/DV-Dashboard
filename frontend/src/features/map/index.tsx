import { useEffect, useState } from "react";
import axios, { AxiosError, AxiosResponse } from "axios";
import MapWithMarkers from "./components/MapWithMarkers";
import OrdersStats from "../../types/Dashboard/OrdersStats";


const INITIAL_ORDERS_STATS_OBJ:OrdersStats = {
    groupName: "",
    ordersHelpers: 0,
    ordersLastTwoWeeks: 0,
    ordersParticipants: 0,
    ordersChildren: 0,
    ordersTotal: 0,
    ordersByDay: {},
    numOfAllergies: {},
    numOfFoodType: {},
    numOfGroups: {},
    allergiesAndDietaryRulesTotal: 0,
    numOfZipCodes: {},
    numOfDietaryRules: {},
}


const ParticipantsMap: React.FC = () => {
    const [ordersStats, setOrdersStats] = useState<OrdersStats>(INITIAL_ORDERS_STATS_OBJ);

    useEffect(() => {
        axios.get("/Stats/Orders")
            .then((res:AxiosResponse<OrdersStats>) => {
                setOrdersStats(res.data);
            })
            .catch((err:AxiosError) => {
                console.error(err.message);
            })
    },[]);

    return (
        <>
            <MapWithMarkers data={ordersStats.numOfZipCodes} />
        </>
    );
};

export default ParticipantsMap;
