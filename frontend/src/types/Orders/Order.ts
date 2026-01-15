export default interface Order{
    id:string
    code:string
    status:string
    item:number
    email:string
    name:string
    street:string
    zipCode:string
    city:string
    isCheckedIn:boolean
    dateOfBirth:string
    membershipNumber:string
    dioezesanverbandId:number
    dioezesanverbandName:string
    group:string
    groupOther:string
    foodType:string
    hasAllergiesOrDietaryRules:boolean
    dietaryRule:string
    allergies:string[]
    allergiesOthers:string
    dateOfArrival:Date
    dateOfDeparture:Date
    transportationMethod:string
    orderDate:Date
    comments:string
    toBeContactedForFoodReasons:boolean
    barName:string
    firstMealOnSite:string | null;
    lastMealOnSite:string | null;
}
