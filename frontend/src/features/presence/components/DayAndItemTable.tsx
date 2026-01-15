import { format } from 'date-fns'
import { de } from 'date-fns/locale';
import React from 'react'

interface DayAndItemTableProps{
    data: Record<string, Record<number, number>>
}

const DayAndItemTable:React.FC<DayAndItemTableProps> = ({data}) => {
    return (
        <div className="overflow-x-auto w-full">
            <table className="table w-full mb-20">
                <thead>
                    <tr>
                        <th></th>
                        <th>Teilnehmer*innen</th>
                        <th>Diözesanhelfer*innen</th>
                        <th>Projekthelfer*innen</th>
                        <th>Bar-/Café-Helfer*innen</th>
                        <th>Projekt-Team</th>
                        <th>Auf- und Abbau-Helfer*innen</th>
                        <th>Gäste (m. Übernachtung)</th>
                        <th>Gäste (o. Übernachtung)</th>
                        <th>Kinder</th>
                    </tr>
                </thead>
                <tbody>
                    {Object.keys(data).map((date, k) => (
                        <tr key={k}>
                            <td>{date === "0001-01-01" ? "Nicht angegeben" : format(new Date(date), "EE dd.MM.yyyy", {locale: de})}</td>
                            <td>{data[date][1]}</td>
                            <td>{data[date][23]}</td>
                            <td>{data[date][5]}</td>
                            <td>{data[date][20]}</td>
                            <td>{data[date][45]}</td>
                            <td>{data[date][46]}</td>
                            <td>{data[date][21]}</td>
                            <td>{data[date][22]}</td>
                            <td>{data[date][44]}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    )
}

export default DayAndItemTable
