import Timeslot from "../../../types/Workshops/Timeslot"

interface WorkshopStatsProps {
    title: string,
    timeslots: Timeslot[],
}

const WorkshopStats: React.FC<WorkshopStatsProps> = ({ title, timeslots }: WorkshopStatsProps) => {
    return (
        <div className="card w-full h-full bg-base-100 shadow-sm">
            <div className="card-body">
                {timeslots.every(t => t.placesAvailable === 0) && <span className="badge badge-xs badge-error">Ausgebucht</span>}
                <div className="flex justify-between">
                    <span className="text-xl">{title}</span>
                </div>
                <ul className="mt-6 flex flex-col gap-2 text-xs">
                    {timeslots.map((t, i) => (
                        <li key={`${title}-${i}`} className="flex justify-between">
                            <div className="stat-value dark:text-slate-300">{t.time ? `${t.time}:` : ""}</div>
                            <div className="stat-value dark:text-slate-300 text-primary">{t.placesAvailable}/{t.totalPlaces}</div>
                        </li>
                    ))}
                </ul>
                <div className="flex justify-end">
                    <div className={"stat-desc"}>verfügbare Plätze</div>
                </div>
            </div>
        </div>
    )
}

export default WorkshopStats
