import axios, { AxiosError, AxiosResponse } from 'axios';
import * as React from 'react';
import { useEffect, useState } from 'react';
import NumOfOrdersByBar from '../../../types/Orders/NumOfOrdersByBar';
import DashboardStats from '../../dashboard/components/DashboardStats';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faBeerMugEmpty, faMugHot, faWineBottle, faWineGlass, faWhiskeyGlass, faMartiniGlassCitrus, faChampagneGlasses, faBottleWater, faGlassWater, faFlask } from '@fortawesome/free-solid-svg-icons';
import { IconDefinition } from '@fortawesome/fontawesome-svg-core';

const BarStats: React.FC = () => {
    const [barStats, setBarStats] = useState<NumOfOrdersByBar>({});
    
    useEffect(() => {
        axios
            .get(`/Orders/Staff/BarStats`)
            .then((res: AxiosResponse<NumOfOrdersByBar>) => {
                setBarStats(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);

    const getRandomIcon = (): IconDefinition => {
        const icons: IconDefinition[] = [
          faBeerMugEmpty, 
          faMugHot, 
          faWineBottle, 
          faWineGlass, 
          faWhiskeyGlass, 
          faMartiniGlassCitrus, 
          faChampagneGlasses, 
          faBottleWater, 
          faGlassWater, 
          faFlask
        ];
        const randomIndex = Math.floor(Math.random() * icons.length);
        return icons[randomIndex];
    };

  return (
    <div className="grid lg:grid-cols-4 mt-2 md:grid-cols-2 grid-cols-1 gap-6 mb-6">
        {Object.entries(barStats).map(([barName, ordersCount]) => (
            <DashboardStats title={barName} value={new Intl.NumberFormat('de-DE').format(ordersCount)} icon={<FontAwesomeIcon icon={getRandomIcon()} size='lg' className="h-6 w-6" />} description='angemeldete Bar-Helfer*innen' colorIndex={1} />
        ))}
    </div>
  );
};

export default BarStats;
