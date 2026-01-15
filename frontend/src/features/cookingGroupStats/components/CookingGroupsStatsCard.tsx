import PresenceDayStats from "../../../types/CookingGroups/PresenceDayStats"
import PresenceDayStatsBarChart from "./PresenceDayStatsBarChart"

interface CookingGroupsStatsCardProps{
    title: string, 
    icon: React.ReactNode, 
    value: string, 
    description: string, 
    colorIndex:number
    presenceDayStats:Record<string, PresenceDayStats>
}

const CookingGroupsStatsCard: React.FC<CookingGroupsStatsCardProps> = ({title, icon, value, description, colorIndex, presenceDayStats}:CookingGroupsStatsCardProps) => {
    const COLORS = ["primary", "primary"]

    const getDescStyle = () => {
        if(description.includes("↗︎"))return "font-bold text-green-700 dark:text-green-300"
        else if(description.includes("↙"))return "font-bold text-rose-500 dark:text-red-400"
        else return ""
    }

    return(
        <div className="card bg-base-100 w-100 shadow-xl p-5">
            <div className="stats shadow mb-5">
                <div className="stat">
                    <div className={`stat-figure dark:text-slate-300 text-${COLORS[colorIndex%2]}`}>{icon}</div>
                    <div className="stat-title dark:text-slate-300">{title}</div>
                    <div className={`stat-value dark:text-slate-300 text-${COLORS[colorIndex%2]}`}>{value}</div>
                    <div className={"stat-desc  " + getDescStyle()}>{description}</div>
                </div>
            </div>
            <figure>
                <PresenceDayStatsBarChart presenceDayStats={presenceDayStats} />
            </figure>
        </div>
    )
}

export default CookingGroupsStatsCard