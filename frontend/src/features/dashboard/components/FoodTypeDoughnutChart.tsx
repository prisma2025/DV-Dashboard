import {
  Chart as ChartJS,
  ArcElement,
  Tooltip,
  Legend,
  ChartOptions,
} from 'chart.js';
import { Doughnut } from 'react-chartjs-2';
import TitleCard from '../../../components/Cards/TitleCard';
import NumOfFoodType from '../../../types/Dashboard/NumOfFoodType';

ChartJS.register(ArcElement, Tooltip, Legend);

interface FoodTypeDoughnutChartProps {
  data: NumOfFoodType;
}

const FoodTypeDoughnutChart: React.FC<FoodTypeDoughnutChartProps> = ({ data }: FoodTypeDoughnutChartProps) => {
  const options: ChartOptions<'doughnut'> = {
    responsive: true,
    plugins: {
      legend: {
        position: 'top',
      },
    },
  };

  const labels = Object.keys(data); 
  const datasetData = Object.values(data);

  const backgroundColors = labels.map((_, index) => {
    const colors = [
      'rgba(255, 99, 132, 0.8)',
      'rgba(54, 162, 235, 0.8)',
      'rgba(255, 206, 86, 0.8)',
      'rgba(75, 192, 192, 0.8)',
      'rgba(153, 102, 255, 0.8)',
      'rgba(255, 159, 64, 0.8)',
    ];
    return colors[index % colors.length];
  });

  const chartData = {
    labels,
    datasets: [
      {
        label: 'Anzahl Personen',
        data: datasetData,
        backgroundColor: backgroundColors,
        borderColor: backgroundColors.map((color) => color.replace('0.8', '1')), 
        borderWidth: 1,
      },
    ],
  };

  return (
    <TitleCard title={"Anzahl Personen nach Essenswunsch"}>
      <Doughnut options={options} data={chartData} />
    </TitleCard>
  );
};

export default FoodTypeDoughnutChart;
