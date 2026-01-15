import React from "react";
import { Bar } from "react-chartjs-2";
import { Chart as ChartJS, CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend } from "chart.js";
import PresenceDayStats from "../../../types/CookingGroups/PresenceDayStats";

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

type PresenceDayStatsBarChartProps = {
    presenceDayStats: Record<string, PresenceDayStats>;
};

const PresenceDayStatsBarChart: React.FC<PresenceDayStatsBarChartProps> = ({ presenceDayStats }) => {
    const dates = Object.keys(presenceDayStats).sort();
    const omnivoreData = dates.map(date => presenceDayStats[date]?.omnivorePresent || 0);
    const vegetarianData = dates.map(date => presenceDayStats[date]?.vegetarianPresent || 0);
    const veganData = dates.map(date => presenceDayStats[date]?.veganPresent || 0);

    const chartData = {
        labels: dates,
        datasets: [
            {
                label: "Omnivor (Alles)",
                data: omnivoreData,
                backgroundColor: 'rgba(255, 99, 132, 0.8)',
            },
            {
                label: "Vegetarisch",
                data: vegetarianData,
                backgroundColor: 'rgba(54, 162, 235, 0.8)',
            },
            {
                label: "Vegan",
                data: veganData,
                backgroundColor: 'rgba(255, 206, 86, 0.8)',
            },
        ],
    };

    const chartOptions = {
        responsive: true,
        plugins: {
            legend: { position: "top" as const },
            title: { display: true, text: "Anwesenheit nach Tagen und Verpflegungsart" },
        },
        scales: {
            x: { title: { display: true, text: "Datum" } },
            y: { title: { display: true, text: "Anzahl Personen" } },
        },
    };

    return <Bar data={chartData} options={chartOptions} />;
};

export default PresenceDayStatsBarChart;
