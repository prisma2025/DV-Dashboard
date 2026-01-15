import {
    Chart as ChartJS,
    Filler,
    ArcElement,
    Tooltip,
    Legend,
    ChartOptions,
} from 'chart.js';
import { Pie } from 'react-chartjs-2';
import TitleCard from '../../../components/Cards/TitleCard';
import React from 'react';

ChartJS.register(ArcElement, Tooltip, Legend,
    Tooltip,
    Filler,
    Legend);

interface CheckinStatusPieChartProps {
    totalOrders: number,
    checkedInOrders: number,
}

const CheckinStatusPieChart: React.FC<CheckinStatusPieChartProps> = ({ totalOrders, checkedInOrders }: CheckinStatusPieChartProps) => {
    const options: ChartOptions<'pie'> = {
        responsive: true,
        plugins: {
            legend: {
                position: 'top',
            },
        },
    };

    const labels = ['Anwesend', 'Abwesend'];

    const data = {
        labels,
        datasets: [
            {
                label: 'Anzahl Personen',
                data: [checkedInOrders, totalOrders-checkedInOrders],
                backgroundColor: [
                    'rgba(255, 99, 255, 0.8)',
                    'rgba(54, 162, 235, 0.8)',
                ],
                borderColor: [
                    'rgba(255, 99, 255, 1)',
                    'rgba(54, 162, 235, 1)',
                ],
                borderWidth: 1,
            }
        ],
    };

    return (
        <TitleCard title={"Anwesenheit auf dem Lager (nach Checkin)"}>
            <div className="max-w-[400px] max-h-[400px] mx-auto">
                <Pie options={options} data={data} />
            </div>
        </TitleCard>
    )
}


export default CheckinStatusPieChart