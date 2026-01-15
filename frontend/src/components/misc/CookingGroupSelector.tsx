import React, { useEffect, useState } from 'react'
import { USER_ROLES } from '../../app/roles'
import { isInRequiredRole } from '../../app/checkRoles';
import CookingGroup from '../../types/CookingGroups/CookingGroup';
import axios, { AxiosError, AxiosResponse } from 'axios';
import { useNavigate, useLocation } from 'react-router-dom';

const CookingGroupSelector: React.FC = () => {
    const [cookingGroups, setCookingGroups] = useState<CookingGroup[]>([]);
    const [selectedGroup, setSelectedGroup] = useState<string>('');
    const navigate = useNavigate();
    const location = useLocation();

    useEffect(() => {
        axios
            .get("/CookingGroups")
            .then((res: AxiosResponse<CookingGroup[]>) => {
                setCookingGroups(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, []);

    useEffect(() => {
        const queryParams = new URLSearchParams(location.search);
        if (selectedGroup) {
            queryParams.set('cookingGroup', selectedGroup);
        } else {
            queryParams.delete('cookingGroup');
        }
        navigate(`?${queryParams.toString()}`, { replace: true });
    }, [selectedGroup, navigate, location.search]);

    const handleChange = (event: React.ChangeEvent<HTMLSelectElement>) => {
        setSelectedGroup(event.target.value);
    };

    return (
        <>
            {isInRequiredRole([USER_ROLES.ADMIN, USER_ROLES.BUNDESAMT]) && <>
                <label className="form-control w-full max-w-xs">
                    <div className="label">
                        <span className="label-text">Kochgruppe wählen</span>
                    </div>
                    <select className="select select-bordered select-sm w-full max-w-xs" value={selectedGroup} onChange={handleChange}>
                        <option value="" >Alle</option>
                        {cookingGroups.map((c, i) => (
                            <option value={c.id} key={i}>{c.name}</option>
                        ))}
                    </select>
                </label>
            </>}
        </>
    )
}

export default CookingGroupSelector;