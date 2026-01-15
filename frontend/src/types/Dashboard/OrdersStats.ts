import NumOfAllergies from "./NumOfAllergies";
import NumOfDietaryRules from "./NumOfDietaryRules";
import NumOfFoodType from "./NumOfFoodType";
import NumOfGroups from "./NumOfGroups";
import NumOfZipCodes from "./NumOfZipCodes";
import OrdersByDay from "./OrdersByDay";

export default interface OrdersStats{
    groupName:string,
    ordersTotal:number,
    ordersTotalCheckedIn:number,
    ordersParticipants:number,
    ordersParticipantsCheckedIn:number,
    ordersHelpers:number,    
    ordersHelpersCheckedIn:number,    
    ordersChildren:number,
    ordersChildrenCheckedIn:number,
    ordersLastTwoWeeks:number,
    ordersByDay:OrdersByDay,
    numOfAllergies:NumOfAllergies,
    numOfFoodType:NumOfFoodType,
    numOfGroups:NumOfGroups,
    allergiesAndDietaryRulesTotal:number,
    numOfZipCodes:NumOfZipCodes,
    numOfDietaryRules:NumOfDietaryRules,
    helpersDv:number,
    helpersDvCheckedIn:number,
    helpersProject:number,
    helpersProjectCheckedIn:number,
    helpersBar:number,
    helpersBarCheckedIn:number,
    helpersTeam:number,
    helpersTeamCheckedIn:number,
    helpersConstructionDismantling:number,
    helpersConstructionDismantlingCheckedIn:number,
    guests:number,
    guestsCheckedIn:number,
}
