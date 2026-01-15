import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  BarElement,
  Title,
  Tooltip,
  Legend,
  ChartOptions,
} from 'chart.js';
import { Bar } from 'react-chartjs-2';
import TitleCard from '../../../components/Cards/TitleCard';
import NumOfGroups from '../../../types/Dashboard/NumOfGroups';

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

interface NumOfGroupsBarChartProps {
  data: NumOfGroups;
}

const NumOfGroupsBarChart: React.FC<NumOfGroupsBarChartProps> = ({ data }: NumOfGroupsBarChartProps) => {
  const options: ChartOptions<'bar'> = {
    responsive: true,
    plugins: {
      legend: {
        position: 'top',
      },
    },
  };

  const labels = Object.keys(data);
  const values = Object.values(data);

  const barData = {
    labels,
    datasets: [
      {
        label: 'Anzahl Anmeldungen',
        data: values,
        backgroundColor: 'rgba(75, 192, 192, 0.8)',
      },
    ],
  };

  return (
    <TitleCard title="Anmeldungen nach Gruppierungen">
      <Bar options={options} data={barData} />
    </TitleCard>
  );
};

export default NumOfGroupsBarChart;
