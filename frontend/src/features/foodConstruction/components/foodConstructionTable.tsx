import { format } from "date-fns/format";
import { de } from 'date-fns/locale';
import { ConstructionPhaseFoodStats } from "../../../types/Food/ConstructionPhaseFoodStats";

interface FoodConstructionTableProps{
    data: ConstructionPhaseFoodStats[]
}

const FoodConstructionTable: React.FC<FoodConstructionTableProps> = ({data}: FoodConstructionTableProps) => {
    return (
        <div className="overflow-x-auto rounded-box border border-base-content/5 bg-base-100">
            <table className="table">
                <thead>
                    <tr>
                    <th>Tag</th>
                    <th>Ernährungsweise</th>
                    <th>Anzahl Personen</th>
                    <th>Unverträglichkeiten und Ernährungsgebote</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((d, k) => (
                        <>
                            <tr key={`${k}-omnivore`}>
                                <td rowSpan={3}>
                                    {format(d.day, 'dd.MM.yyyy') === "01.01.0001" ? "" : format(d.day, 'EE dd.MM.yyyy', {locale: de})}
                                </td>
                                <td>Omnivor (Alles)</td>
                                <td>{d.numOmnivore}</td>
                                <td>{d.allergiesOmnivore}</td>
                            </tr>
                            <tr key={`${k}-vegetarian`}>
                                <td>Vegetarisch</td>
                                <td>{d.numVegetarian}</td>
                                <td>{d.allergiesVegetarian}</td>
                            </tr>
                            <tr key={`${k}-vegan`}>
                                <td>Vegan</td>
                                <td>{d.numVegan}</td>
                                <td>{d.allergiesVegan}</td>
                            </tr>
                        </>
                    ))}
                </tbody>
            </table>
        </div>
    )
}

export default FoodConstructionTable;
