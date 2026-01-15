import Timeslot from "./Timeslot";

type WorkshopMap = {
    [category: string]: {
      [title: string]: Timeslot[];
    };
  };

export default WorkshopMap;
