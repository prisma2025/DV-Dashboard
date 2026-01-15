import {
    Chart as ChartJS,
    ArcElement,
    Tooltip,
    Legend,
    ChartOptions,
  } from 'chart.js';
  import { Doughnut } from 'react-chartjs-2';
import React, { useState } from 'react'
import NumOfAllergiesList from '../../dashboard/components/NumOfAllergiesList';
import FoodGroupStats from '../../../types/Food/FoodGroupStats';

ChartJS.register(ArcElement, Tooltip, Legend);

interface FoodGroupCardProps{
    data: FoodGroupStats
}

const FoodGroupCard:React.FC<FoodGroupCardProps> = ({data}) => {
    const [isAllergiesCollapsed, setIsAllergiesCollapsed] = useState(true);
    
    const options: ChartOptions<'doughnut'> = {
        responsive: true,
        plugins: {
          legend: {
            position: 'top',
          },
        },
      };
    
      const labels = Object.keys(data.numOfFoodType); 
      const datasetData = Object.values(data.numOfFoodType);

      const colorMap: Record<string, string> = {
        "Omnivor (Alles)": 'rgba(255, 99, 132, 0.8)',
        "Vegetarisch": 'rgba(54, 162, 235, 0.8)',
        "Vegan": 'rgba(255, 206, 86, 0.8)',
      };
      
      const backgroundColors = labels.map(label => colorMap[label] || 'rgba(200, 200, 200, 0.8)');
    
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
        <div className={"card w-full p-6 bg-base-200 shadow-xl"}>
            <div className='font-bold'>{data.groupName}</div>
            
            <div className="grid grid-cols-3 mt-4 gap-6">
                <div className='card bg-base-100 p-2 flex flex-col align-center items-center'>
                    <div className='font-semibold text-lg'>{data.numOfFoodType["Omnivor (Alles)"] ? data.numOfFoodType["Omnivor (Alles)"] : 0 }</div>
                    <div>Omnivor</div>
                </div>
                <div className='card bg-base-100 p-2 flex flex-col align-center items-center'>
                    <div className='font-semibold text-lg'>{data.numOfFoodType["Vegetarisch"]  ? data.numOfFoodType["Vegetarisch"] : 0}</div>
                    <div>Vegetarisch</div>
                </div>
                <div className='card bg-base-100 p-2 flex flex-col align-center items-center'>
                    <div className='font-semibold text-lg'>{data.numOfFoodType["Vegan"] ? data.numOfFoodType["Vegan"] : 0 }</div>
                    <div>Vegan</div>
                </div>
            </div>
        
            <div className='px-10 mt-5'>
                <Doughnut options={options} data={chartData} />
            </div>
            
            <div className="mt-5">
                <button
                    className="btn btn-primary w-full"
                    onClick={() => setIsAllergiesCollapsed(!isAllergiesCollapsed)}
                >
                    {isAllergiesCollapsed ? "Allergien und Speisegebote einblenden" : "Allergien und Speisegebote ausblenden"}
                </button>
                {!isAllergiesCollapsed && (
                    <div className="mt-4">
                        <NumOfAllergiesList
                            allergies={data.numOfAllergies}
                            dietaryRules={data.numOfDietaryRules}
                        />
                    </div>
                )}
            </div>
        </div>
    )
}

export default FoodGroupCard;