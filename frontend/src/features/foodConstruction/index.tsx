import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { AppDispatch } from "../../app/store";
import axios, { AxiosError, AxiosResponse } from "axios";
import { ArrowPathIcon } from "@heroicons/react/24/outline";
import LoadingIndicator from "../../components/Loading/LoadingIndicator";
import FoodConstructionTable from "./components/foodConstructionTable";
import { ConstructionPhaseFoodStats } from "../../types/Food/ConstructionPhaseFoodStats";

const TopSideButtons: React.FC<{ refreshData: () => void }> = ({
    refreshData,
}) => {
    return (
        <div className='flex justify-between items-end'>
            <button className="btn btn-sm normal-case btn-neutral mr-4" onClick={refreshData}>
                <ArrowPathIcon className="w-4 mr-2" />
                Neu Laden
            </button>     
        </div>
    );
};

const FoodConstruction: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [foodData, setFoodData] = useState<ConstructionPhaseFoodStats[]>([]);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());
    const [foodStatsLoading, setFoodStatsLoading] = useState<boolean>(true);

    useEffect(() => {
        axios
            .get(`/FoodStats/ConstructionPhase`)
            .then((res: AxiosResponse<ConstructionPhaseFoodStats[]>) => {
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
    
    return (
        <>
            <TitleCard title="Verpflegung Auf-/Abbau" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} />}>
                <div className="overflow-x-auto w-full">
                     {foodStatsLoading 
                        ? <LoadingIndicator />
                        : <>
                            <FoodConstructionTable data={foodData} />
                        </>
                    }
                </div>
            </TitleCard>
        </>
    );
};

export default FoodConstruction;
