import { useEffect, useState } from "react";
import TitleCard from "../../components/Cards/TitleCard";
import axios, { AxiosError, AxiosResponse } from "axios";
import DayAndItemTable from "./components/DayAndItemTable";

const Presence: React.FC = () => {
    const [arrivalDayStats, setArrivalDayStats] = useState<Record<string, Record<number, number>>>({});
    const [presenceDayStats, setPresenceDayStats] = useState<Record<string, Record<number, number>>>({});
    const [departureDayStats, setDepartureDayStats] = useState<Record<string, Record<number, number>>>({});
    
    useEffect(() => {
        axios
            .get(`/Presence/OrdersByArrival`)
            .then((res: AxiosResponse<Record<string, Record<number,number>>>) => {
                setArrivalDayStats(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);
    
    
    useEffect(() => {
        axios
            .get(`/Presence/OrdersByPresence`)
            .then((res: AxiosResponse<Record<string, Record<number,number>>>) => {
                setPresenceDayStats(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);
    
    useEffect(() => {
        axios
            .get(`/Presence/OrdersByDeparture`)
            .then((res: AxiosResponse<Record<string, Record<number,number>>>) => {
                setDepartureDayStats(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);

    return (
        <>
            <TitleCard title="Anwesenheit" background="bg-base-200" topMargin="mt-2" TopSideButtons={<></>}>
                <h3 className="font-bold">Anreise</h3>
                <hr className="mb-2"/>
                <DayAndItemTable data={arrivalDayStats} />

                <h3 className="font-bold">Anwesenheit</h3>
                <hr className="mb-2"/>
                <DayAndItemTable data={presenceDayStats} />

                <h3 className="font-bold">Abreise</h3>
                <hr className="mb-2"/>
                <DayAndItemTable data={departureDayStats} />
            </TitleCard>
        </>
    );
};

export default Presence;
