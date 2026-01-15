import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { AppDispatch } from "../../app/store";
import axios, { AxiosError, AxiosResponse } from "axios";
import SkillsOrder from "../../types/Orders/SkillsOrder";
import PaginationResult from "../../types/App/PaginationResult";
import { useSearchParams } from "react-router-dom";
import { ArrowPathIcon, ArrowDownOnSquareIcon } from "@heroicons/react/24/outline";
import SkillsOrdersTable from "./components/SkillsOrdersTable";

const TopSideButtons: React.FC<{ refreshData: () => void; }> = ({
    refreshData,
}) => {
    const downloadExcel = async () => {
        try {
          const response = await axios.get(`/Orders/Skills/DownloadExcel`, {
            responseType: 'blob'
          });
    
          const url = window.URL.createObjectURL(new Blob([response.data]));
          const link = document.createElement('a');
          link.href = url;
          link.setAttribute('download', 'prisma-anmeldungen-skills.xlsx');
          document.body.appendChild(link);
          link.click();
    
          link.remove();
          window.URL.revokeObjectURL(url);
        } catch (error) {
          console.error('Error downloading the Excel file', error);
        }
    };

    return (
        <div className='flex justify-between items-end'>
            <button className="btn btn-sm normal-case btn-neutral mr-4" onClick={refreshData}>
                <ArrowPathIcon className="w-4 mr-2" />
                Neu Laden
            </button>
            <button onClick={downloadExcel} className="btn btn-sm btn-outline ml-2"><ArrowDownOnSquareIcon className="w-5"/>Als Excel herunterladen</button>
        </div>
    );
};

const Orders: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [ordersData, setOrdersData] = useState<PaginationResult<SkillsOrder>>();
    const [orders, setOrders] = useState<SkillsOrder[]>([]);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());
    const [searchParams] = useSearchParams();

    const skip = searchParams.get("skip") ?? "0";
    const top = searchParams.get("top") ?? "20";

    useEffect(() => {
        axios
            .get(`/Orders/Skills?skip=${skip}&top=${top}`)
            .then((res: AxiosResponse<PaginationResult<SkillsOrder>>) => {
                setOrdersData(res.data);
                setOrders(res.data.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, [dispatch, timestamp, skip, top]);

    const refreshData = () => {
        setTimestamp(new Date().toISOString());
    };

    return (
        <>
            <TitleCard title="Anmeldungen" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} />}>
                <SkillsOrdersTable orders={orders} ordersData={ordersData} />
            </TitleCard>
        </>
    );
};

export default Orders;
