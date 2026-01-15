import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { AppDispatch } from "../../app/store";
import axios, { AxiosError, AxiosResponse } from "axios";
import { ArrowDownOnSquareIcon, ArrowPathIcon } from "@heroicons/react/24/outline";
import FoodGroupCard from "./components/FoodGroupCard";
import FoodGroupStats from "../../types/Food/FoodGroupStats";
import SpecialFoodOrdersTable from "./components/SpecialFoodOrdersTable";
import LoadingIndicator from "../../components/Loading/LoadingIndicator";
import Subtitle from "../../components/Typography/Subtitle";

const TopSideButtons: React.FC<{ refreshData: () => void }> = ({
    refreshData,
}) => {
    const downloadOrgaToolCsv = async () => {
        try {
          const response = await axios.get(`/FoodStats/DownloadCsvForOrgaTool`, {
            responseType: 'blob'
          });
    
          const url = window.URL.createObjectURL(new Blob([response.data]));
          const link = document.createElement('a');
          link.href = url;
          link.setAttribute('download', 'prisma-anmeldungen-verpflegung.csv');
          document.body.appendChild(link);
          link.click();
    
          link.remove();
          window.URL.revokeObjectURL(url);
        } catch (error) {
          console.error('Error downloading the CSV file', error);
        }
    };

    return (
        <div className='flex justify-between items-end'>
            <button onClick={downloadOrgaToolCsv} className="btn btn-sm btn-outline mr-4"><ArrowDownOnSquareIcon className="w-5"/>CSV für Planungstool</button>
            <button className="btn btn-sm normal-case btn-neutral mr-4" onClick={refreshData}>
                <ArrowPathIcon className="w-4 mr-2" />
                Neu Laden
            </button>     
        </div>
    );
};

const Merch: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [foodData, setFoodData] = useState<FoodGroupStats[]>([]);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());
    const [foodStatsLoading, setFoodStatsLoading] = useState<boolean>(true);

    useEffect(() => {
        axios
            .get(`/FoodStats`)
            .then((res: AxiosResponse<FoodGroupStats[]>) => {
                setFoodData(res.data);
                setFoodStatsLoading(false);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, [dispatch, timestamp]);

    const refreshData = () => {
        setTimestamp(new Date().toISOString());
    };

    const downloadExcel = async () => {
        try {
          const response = await axios.get(`/FoodStats/OrdersWithSpecialFood/DownloadExcel`, {
            responseType: 'blob'
          });
    
          const url = window.URL.createObjectURL(new Blob([response.data]));
          const link = document.createElement('a');
          link.href = url;
          link.setAttribute('download', 'prisma-anmeldungen-verpflegung.xlsx');
          document.body.appendChild(link);
          link.click();
    
          link.remove();
          window.URL.revokeObjectURL(url);
        } catch (error) {
          console.error('Error downloading the Excel file', error);
        }
    };

    return (
        <>
            <TitleCard title="Verpflegung" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} />}>
                <div className="overflow-x-auto w-full">
                    {foodStatsLoading 
                        ? <LoadingIndicator />
                        : <>
                            <h2 className='text-xl mt-10 font-bold'>Kochgruppen (TN, Kinder, Diözesanhelfende + Bars):</h2>
                            <hr className="h-px my-3 bg-gray-300 border-0 dark:bg-gray-700" />
                            <div className="grid xl:grid-cols-3 lg:grid-cols-2 mt-4 grid-cols-1 gap-6">
                                {foodData?.filter(data => data.groupType === "CookingGroup").map(data => (
                                    <FoodGroupCard key={data.groupId} data={data} />
                                ))}
                            </div>
                        </>
                    }
                    <div className="mt-10">
                        <Subtitle styleClass="">
                            Anmeldungen mit Besonderheiten: 
                            <div className="inline-block float-right">
                                <button onClick={downloadExcel} className="btn btn-sm btn-outline ml-2"><ArrowDownOnSquareIcon className="w-5"/>Als Excel herunterladen</button>
                            </div>
                        </Subtitle>
                    </div>
                    <hr className="h-px my-3 bg-gray-300 border-0 dark:bg-gray-700" />
                    <SpecialFoodOrdersTable />                
                </div>
            </TitleCard>
        </>
    );
};

export default Merch;
