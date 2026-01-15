import React from "react";
import TitleCard from "../../../components/Cards/TitleCard";
import NumOfAllergies from "../../../types/Dashboard/NumOfAllergies";
import NumOfDietaryRules from "../../../types/Dashboard/NumOfDietaryRules";

interface NumOfAllergiesListProps {
  allergies: NumOfAllergies;
  dietaryRules: NumOfDietaryRules 
}

const NumOfAllergiesList: React.FC<NumOfAllergiesListProps> = ({ allergies, dietaryRules }: NumOfAllergiesListProps) => {
  return (
    <TitleCard title={"Unverträglichkeiten und Speisegebote"}>
      <div className="overflow-x-auto">
        <table className="table w-full">
          <thead>
            <tr>
              <th></th>
              <th className="normal-case">Anzahl Personen</th>
              <th className="normal-case">Allergie</th>
            </tr>
          </thead>
          <tbody>
            {
              Object.entries(allergies).map(([allergy, count], index) => (
                <tr key={index}>
                  <th>{index + 1}</th>
                  <td>{count}</td>
                  <td>{allergy}</td>
                </tr>
              ))
            }
          </tbody>
        </table>
        <table className="table w-full mt-10">
          <thead>
            <tr>
              <th></th>
              <th className="normal-case">Anzahl Personen</th>
              <th className="normal-case">Speisegebot</th>
            </tr>
          </thead>
          <tbody>
            {
              Object.entries(dietaryRules).map(([allergy, count], index) => (
                <tr key={`rules-${index}`}>
                  <th>{index + 1}</th>
                  <td>{count}</td>
                  <td>{allergy}</td>
                </tr>
              ))
            }
          </tbody>
        </table>
      </div>
    </TitleCard>
  );
};

export default NumOfAllergiesList;

