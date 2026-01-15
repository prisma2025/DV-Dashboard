
import axios, { AxiosError, AxiosResponse } from "axios";
import { useEffect, useState } from "react";
import Workshop from "../../types/Workshops/Workshop";
import WorkshopMap from "../../types/Workshops/WorkshopMap";
import WorkshopStats from "./components/WorkshopStats";

const parseWorkshops = (
    workshops: Array<Workshop>
  ): WorkshopMap => {
    const result: WorkshopMap = {};
  
    for (const { name, id, totalPlaces, placesAvailable } of workshops) {
      const parts = name.split(" | ").map((part) => part.trim());
  
      let category: string;
      let time: string | undefined;
      let title: string;
  
      if (parts.length === 3) {
        [category, time, title] = parts;
      } else if (parts.length === 2) {
        [category, title] = parts;
        time = undefined;
      } else {
        continue;
      }
  
      if (!result[category]) result[category] = {};
      if (!result[category][title]) result[category][title] = [];
  
      result[category][title].push({ id, time, totalPlaces, placesAvailable });
    }
  
    return result;
  };

const Workshops: React.FC = () => {
    const [workshops, setWorkshops] = useState<WorkshopMap>({});
    
    useEffect(() => {
        axios
            .get(`/Workshops`)
            .then((res: AxiosResponse<Array<Workshop>>) => {
                const workshopMap = parseWorkshops(res.data)
                setWorkshops(workshopMap);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);

    return (
        <div>
            {Object.entries(workshops).map(([category, categoryWorkshops]) => (
                <>
                    <h2 className="text-xl font-semibold mb-2">{category}</h2>
                    <div key={category} className="grid lg:grid-cols-4 md:grid-cols-2 mt-2 grid-cols-1 gap-6 mb-6 items-stretch">
                        {Object.entries(categoryWorkshops).map(([title, timeslots]) => (
                            <div key={title} className="mb-4 h-full">
                                <WorkshopStats
                                    title={title}
                                    timeslots={timeslots}
                                    />
                            </div>
                        ))}
                    </div>
                </>
            ))}
        </div>

    );
};

export default Workshops;
