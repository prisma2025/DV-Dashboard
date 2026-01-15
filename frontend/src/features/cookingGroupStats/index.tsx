import { useEffect, useState } from "react";
import TitleCard from "../../components/Cards/TitleCard";
import axios, { AxiosError, AxiosResponse } from "axios";

import CookingGroupStat from "../../types/CookingGroups/CookingGroupStats";
import CookingGroupsStatsCard from "./components/CookingGroupsStatsCard";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faUtensils } from "@fortawesome/free-solid-svg-icons";

const CookingGroupStats: React.FC = () => {
    const [cookingGroupStats, setCookingGroupStats] = useState<Record<string, CookingGroupStat>>({});
    
    useEffect(() => {
        axios
            .get(`/Stats/CookingGroups`)
            .then((res: AxiosResponse<Record<string, CookingGroupStat>>) => {
                setCookingGroupStats(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);

    return (
        <>
            <TitleCard title="Kochgruppen" background="bg-base-200" topMargin="mt-2" TopSideButtons={<></>}>
                <div className="grid lg:grid-cols-2 mt-2 md:grid-cols-2 grid-cols-1 gap-6 mb-6">
                    {Object.entries(cookingGroupStats).map(([cookingGroupName, cookingGroupStat], index) => (
                        <CookingGroupsStatsCard title={cookingGroupName} value={new Intl.NumberFormat('de-DE').format(cookingGroupStat.numParticipantsAndHelpersTotal)} icon={<FontAwesomeIcon icon={faUtensils} size='lg' className="h-6 w-6" />} description='angemeldete TN + DV-Helfende' colorIndex={1} presenceDayStats={cookingGroupStat.presenceDayStats} key={index} />
                    ))}
                </div>
            </TitleCard>
        </>
    );
};

export default CookingGroupStats;
