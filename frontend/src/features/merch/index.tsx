import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { AppDispatch } from "../../app/store";
import axios, { AxiosError, AxiosResponse } from "axios";
import { ArrowPathIcon } from "@heroicons/react/24/outline";
import MerchOrderOverviewItem from "../../types/Merch/MerchOrderOverviewItem";
import GroupedTable from "./components/GroupedTable";
import DashboardStats from "../dashboard/components/DashboardStats";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faClock } from "@fortawesome/free-solid-svg-icons";

const TopSideButtons: React.FC<{ refreshData: () => void }> = ({
    refreshData,
}) => {
    return (
        <div className="inline-block float-right">
            <button className="btn btn-sm normal-case btn-neutral mr-4" onClick={refreshData}>
                <ArrowPathIcon className="w-4 mr-2" />
                Neu Laden
            </button>
        </div>
    );
};

const Merch: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [ordersOverviewData, setOrdersOverviewData] = useState<MerchOrderOverviewItem[]>([]);
    const [numHalstuchWaiting, setNumHalstuchWaiting] = useState<number>(0);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());

    useEffect(() => {
        axios
            .get(`/MerchOrders/Overview`)
            .then((res: AxiosResponse<MerchOrderOverviewItem[]>) => {
                setOrdersOverviewData(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
        
        axios
            .get(`/MerchOrders/HalstuchWaitinglist`)
            .then((res: AxiosResponse<number>) => {
                setNumHalstuchWaiting(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, [dispatch, timestamp]);

    const refreshData = () => {
        setTimestamp(new Date().toISOString());
    };

    return (
        <>
            <TitleCard title="Merch" background="bg-base-200" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} />}>
                <div className="overflow-x-auto w-full">
                    <GroupedTable data={ordersOverviewData} />
                </div>
                <div className="grid lg:grid-cols-4 mt-2 md:grid-cols-2 grid-cols-1 gap-6 mb-6 mt-6">
                    <DashboardStats title="Anzahl Halstücher auf der Warteliste:" value={new Intl.NumberFormat('de-DE').format(numHalstuchWaiting)} icon={<FontAwesomeIcon icon={faClock} size='lg' className="h-6 w-6" />} description='' colorIndex={1} />
                </div>
            </TitleCard>
        </>
    );
};

export default Merch;
