import { format } from 'date-fns'
import { de } from 'date-fns/locale';
import React from 'react'

interface StaffFoodTableProps {
    data: Record<string, Record<string, Record<number, number>>>
}

const mealOrder = ["Frühstück", "Mittagessen", "Abendessen", "Unklar"];

const StaffFoodTable: React.FC<StaffFoodTableProps> = ({ data }) => {
    return (
        <div className="overflow-x-auto w-full">
            <table className="table w-full mb-20">
                <thead>
                    <tr>
                        <th></th>
                        <th></th>
                        <th>Diözesanhelfer*innen</th>
                        <th>Projekthelfer*innen</th>
                        <th>Bar-/Café-Helfer*innen</th>
                        <th>Projekt-Team</th>
                        <th>Auf- und Abbau-Helfer*innen</th>
                        <th>Gäste (m. Übernachtung)</th>
                    </tr>
                </thead>
                <tbody>
                    {Object.keys(data).map((date, k) => {
                        const availableMeals = mealOrder.filter(meal => data[date][meal] !== undefined);

                        return (
                            <React.Fragment key={date}>
                                {availableMeals.map((meal, i) => (
                                    <tr key={`${meal}-${k}`} className={i === 0 ? "border-t-2 border-b-0 border-gray-300" : ""}>
                                        {i === 0 && (
                                            <td rowSpan={availableMeals.length}>
                                                {date === "0001-01-01"
                                                    ? "Nicht angegeben"
                                                    : format(new Date(date), "EE dd.MM.yyyy", { locale: de })}
                                            </td>
                                        )}
                                        <td>{meal}</td>
                                        <td>{data[date][meal][23]}</td>
                                        <td>{data[date][meal][5]}</td>
                                        <td>{data[date][meal][20]}</td>
                                        <td>{data[date][meal][45]}</td>
                                        <td>{data[date][meal][46]}</td>
                                        <td>{data[date][meal][21]}</td>
                                    </tr>
                                ))}
                            </React.Fragment>
                        );
                    })}
                </tbody>
            </table>
        </div>
    )
}

export default StaffFoodTable;
