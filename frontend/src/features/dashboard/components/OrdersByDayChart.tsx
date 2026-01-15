import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Filler,
  Legend,
  ChartOptions,
} from 'chart.js';
import { Line } from 'react-chartjs-2';
import TitleCard from '../../../components/Cards/TitleCard';
import OrdersByDay from '../../../types/Dashboard/OrdersByDay';
import { format } from 'date-fns';

ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Filler,
  Legend
);

interface LineChartProps {
  ordersByDay: OrdersByDay;
}

const OrdersByDayChart: React.FC<LineChartProps> = ({ ordersByDay }) => {
  const formatOrdersByDay = (ordersByDay: OrdersByDay): Record<string, number> => {
    const formattedOrdersByDay: Record<string, number> = {};
  
    Object.keys(ordersByDay).forEach((key) => {
      const formattedKey = format(new Date(key), 'dd.MM.yyyy');
      formattedOrdersByDay[formattedKey] = ordersByDay[key];
    });
  
    return formattedOrdersByDay;
  };

  const options: ChartOptions<'line'> = {
    responsive: true,
    plugins: {
      legend: {
        position: 'top',
      },
    },
  };

  const modifiedOrdersByDay = formatOrdersByDay(ordersByDay);

  const labels = Object.keys(modifiedOrdersByDay);
  const dataValues = labels.map((date) => modifiedOrdersByDay[date]);

  const data = {
    labels,
    datasets: [
      {
        fill: true,
        label: 'Anmeldungen nach Tagen',
        data: dataValues,
        borderColor: 'rgb(53, 162, 235)',
        backgroundColor: 'rgba(53, 162, 235, 0.5)',
      },
    ],
  };

  return (
    <TitleCard title={'Anmeldungen nach Tagen'}>
      <Line data={data} options={options} />
    </TitleCard>
  )
}

export default OrdersByDayChart
