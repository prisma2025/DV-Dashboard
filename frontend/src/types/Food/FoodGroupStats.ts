import NumOfAllergies from "../Dashboard/NumOfAllergies";
import NumOfDietaryRules from "../Dashboard/NumOfDietaryRules";
import NumOfFoodType from "../Dashboard/NumOfFoodType";

export default interface FoodGroupStats{
    groupName: string;
    groupId: string;
    groupType: string;
    numOfAllergies:NumOfAllergies,
    numOfFoodType:NumOfFoodType,
    numOfDietaryRules:NumOfDietaryRules
}
