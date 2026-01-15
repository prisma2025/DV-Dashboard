import {
    Chart as ChartJS,
    CategoryScale,
    LinearScale,
    BarElement,
    Title,
    Tooltip,
    Legend
} from 'chart.js';
import type { ChartOptions } from 'chart.js';
import { Bar } from 'react-chartjs-2';
import TitleCard from '../../../components/Cards/TitleCard';

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

interface CheckinStatusByItemsBarChartProps {
        ordersParticipants:number,
        ordersParticipantsCheckedIn:number,  
        ordersChildren:number,
        ordersChildrenCheckedIn:number,
        helpersDv:number,
        helpersDvCheckedIn:number,
        helpersBar:number,
        helpersBarCheckedIn:number,
        helpersProject:number,
        helpersProjectCheckedIn:number,
        helpersTeam:number,
        helpersTeamCheckedIn:number,
        helpersConstructionDismantling:number,
        helpersConstructionDismantlingCheckedIn:number,
        guests:number,
        guestsCheckedIn:number,
        showOnlyItemsForDv?:boolean
}

const CheckinStatusByItemsBarChart: React.FC<CheckinStatusByItemsBarChartProps> = (
    {
        ordersParticipants,
        ordersParticipantsCheckedIn,
        ordersChildren,
        ordersChildrenCheckedIn,
        helpersDv,
        helpersDvCheckedIn,
        helpersBar,
        helpersBarCheckedIn,
        helpersProject,
        helpersProjectCheckedIn,
        helpersTeam,
        helpersTeamCheckedIn,
        helpersConstructionDismantling,
        helpersConstructionDismantlingCheckedIn,
        guests,
        guestsCheckedIn,
        showOnlyItemsForDv = true
    }:CheckinStatusByItemsBarChartProps) => {

    const options: ChartOptions<'bar'> = {
        responsive: true,
        plugins: {
            legend: {
                position: 'top',
            },
        },
    };

    const labels = showOnlyItemsForDv 
        ? ["Teilnehmer*innen", "DV-Helfer*innen", "Bar-Helfer*innen", "Kinder"]
        : ["Teilnehmer*innen", "DV-Helfer*innen", "Bar-Helfer*innen", "Kinder", "Gäste", "Auf/Abbau-Helfer*innen", "Projekt-Helfer*innen", "Team"]

    const datasets = showOnlyItemsForDv
        ? [
            {
                label: 'Gesamt',
                data: [ordersParticipants, helpersDv, helpersBar, ordersChildren],
                backgroundColor: 'rgba(255, 99, 132, 1)',
            },
            {
                label: 'Anwesend',
                data: [ordersParticipantsCheckedIn, helpersDvCheckedIn, helpersBarCheckedIn, ordersChildrenCheckedIn],
                backgroundColor: 'rgba(53, 162, 235, 1)',
            },
        ]
        : [
            {
                label: 'Gesamt',
                data: [ordersParticipants, helpersDv, helpersBar, ordersChildren, guests, helpersConstructionDismantling, helpersProject, helpersTeam],
                backgroundColor: 'rgba(255, 99, 132, 1)',
            },
            {
                label: 'Anwesend',
                data: [ordersParticipantsCheckedIn, helpersDvCheckedIn, helpersBarCheckedIn, ordersChildrenCheckedIn, guestsCheckedIn, helpersConstructionDismantlingCheckedIn, helpersProjectCheckedIn, helpersTeamCheckedIn],
                backgroundColor: 'rgba(53, 162, 235, 1)',
            },
        ]
    
    const data = {
        labels,
        datasets: datasets,
    };

    return (
        <TitleCard title={"Anwesenheit auf dem Lager (nach Checkin)"} >
            <Bar options={options} data={data} />
        </TitleCard>
    );
};

export default CheckinStatusByItemsBarChart;