import { useEffect, useState } from "react";
import TitleCard from "../../components/Cards/TitleCard";
import axios, { AxiosError, AxiosResponse } from "axios";
import StaffFoodTable from "./components/StaffFoodTable";
import { ArrowDownOnSquareIcon } from "@heroicons/react/24/outline";

const TopSideButtons: React.FC = () => {
    const downloadExcel = async () => {
        try {
          const response = await axios.get(`/Presence/StaffOrdersByMealPresence/DownloadExcel`, {
            responseType: 'blob'
          });
          
          const url = window.URL.createObjectURL(new Blob([response.data]));
          const link = document.createElement('a');
          link.href = url;
          link.setAttribute('download', 'prisma-anwesenheit-mahlzeiten.xlsx');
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
            <button onClick={downloadExcel} className="btn btn-sm btn-outline ml-2"><ArrowDownOnSquareIcon className="w-5"/>Als Excel herunterladen</button>
        </div>
    );
};

const StaffFood: React.FC = () => {
    const [staffFoodStats, setStaffFoodStats] = useState<Record<string, Record<string, Record<number, number>>>>({});
    
    useEffect(() => {
        axios
            .get(`/Presence/StaffOrdersByMealPresence`)
            .then((res: AxiosResponse<Record<string, Record<string, Record<number, number>>>>) => {
                setStaffFoodStats(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);

    return (
        <>
            <TitleCard title="Anwesenheit" background="bg-base-200" topMargin="mt-2" TopSideButtons={<TopSideButtons />}>
                <h3 className="font-bold">Anwesenheit bei den Mahlzeiten:</h3>
                <p className="mb-5">Ausgenommen sind die Bar "Breakfast Bay" und die Kochgruppe "Rottenburg-Stuttgart und Speyer"</p>
                <hr className="mb-2"/>
                <StaffFoodTable data={staffFoodStats} />
            </TitleCard>
        </>
    );
};

export default StaffFood;
