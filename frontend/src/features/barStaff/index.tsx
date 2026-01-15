import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { AppDispatch } from "../../app/store";
import axios, { AxiosError, AxiosResponse } from "axios";
import PaginationResult from "../../types/App/PaginationResult";
import { useSearchParams, useNavigate } from "react-router-dom";
import { ArrowPathIcon, ArrowDownOnSquareIcon } from "@heroicons/react/24/outline";
import SearchBar from "../../components/Input/SearchBar";
import BarStaffOrdersTable from "./components/BarStaffOrdersTable";
import StaffOrder from "../../types/Orders/StaffOrder";
import BarStats from "./components/BarStats";

const TopSideButtons: React.FC<{ refreshData: () => void; setSearchText: (text: string) => void }> = ({
    refreshData,
    setSearchText,
}) => {
    const [searchText, setLocalSearchText] = useState<string>("");

    const handleSearch = (text: string) => {
        setLocalSearchText(text);
        setSearchText(text);
    };
    
    const downloadExcel = async () => {
        try {
          const response = await axios.get(`/Orders/Staff/Bar/DownloadExcel`, {
            responseType: 'blob'
          });
    
          const url = window.URL.createObjectURL(new Blob([response.data]));
          const link = document.createElement('a');
          link.href = url;
          link.setAttribute('download', 'prisma-anmeldungen-barhelfende.xlsx');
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
            <SearchBar searchText={searchText} styleClass="mr-4" setSearchText={handleSearch} />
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
    const navigate = useNavigate();
    const [ordersData, setOrdersData] = useState<PaginationResult<StaffOrder>>();
    const [orders, setOrders] = useState<StaffOrder[]>([]);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());
    const [searchText, setSearchText] = useState<string>("");
    const [searchParams, setSearchParams] = useSearchParams();

    const skip = searchParams.get("skip") ?? "0";
    const top = searchParams.get("top") ?? "20";
    const cookingGroupId = searchParams.get("cookingGroup") ?? "";

    useEffect(() => {
        axios
            .get(`/Orders/Staff/Bar?skip=${skip}&top=${top}&searchTerm=${encodeURIComponent(searchText)}`)
            .then((res: AxiosResponse<PaginationResult<StaffOrder>>) => {
                setOrdersData(res.data);
                setOrders(res.data.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, [dispatch, timestamp, skip, top, searchText, cookingGroupId]);

    const refreshData = () => {
        setTimestamp(new Date().toISOString());
    };

    const handleSearchTextChange = (text: string) => {
        setSearchText(text);

        const newParams = new URLSearchParams(searchParams.toString());
        newParams.set("skip", "0");
        newParams.set("top", "20");
        newParams.set("searchTerm", text);
        setSearchParams(newParams);
        navigate(`?${newParams.toString()}`);
    };

    return (
        <>
            <BarStats />
            <TitleCard title="Barhelfende" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} setSearchText={handleSearchTextChange} />}>
                <BarStaffOrdersTable orders={orders} ordersData={ordersData} />
            </TitleCard>
        </>
    );
};

export default Orders;
