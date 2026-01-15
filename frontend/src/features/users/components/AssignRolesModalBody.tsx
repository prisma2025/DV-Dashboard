import React, { useState, useEffect } from "react";
import axios from "axios";
import { useDispatch } from "react-redux";
import { showNotification } from "../../common/headerSlice";
import { AppDispatch } from "../../../app/store";
import AssignRolesDto from "../../../types/User/AssignRolesDto";
import ErrorText from "../../../components/Typography/ErrorText";

interface Role {
    id: string;
    name: string;
}

interface CookingGroup {
    id: string;
    name: string;
}

interface AssignRolesModalBodyProps {
    extraObject: AssignRolesDto;
    closeModal: (e: React.MouseEvent<HTMLElement>) => void;
    onConfirm: (() => void)|null
}

const AssignRolesModalBody: React.FC<AssignRolesModalBodyProps> = ({ extraObject, closeModal, onConfirm }) => {
    const dispatch = useDispatch<AppDispatch>();
    const [errorMessage, setErrorMessage] = useState("");
    const [availableRoles, setAvailableRoles] = useState<Role[]>([]);
    const [userRoles, setUserRoles] = useState<Role[]>([]);
    const [cookingGroups, setCookingGroups] = useState<CookingGroup[]>([]);
    const [selectedCookingGroup, setSelectedCookingGroup] = useState(extraObject.selectedCookingGroupId || "");

    useEffect(() => {
        const fetchRoles = async () => {
            try {
                const rolesResponse = await axios.get<Role[]>("/Roles");
                setAvailableRoles(rolesResponse.data);

                const userRolesResponse = await axios.get<Role[]>(`/Users/${extraObject.userId}/Roles`);
                setUserRoles(userRolesResponse.data);

                const cookingGroupsResponse = await axios.get<CookingGroup[]>("/CookingGroups");
                setCookingGroups(cookingGroupsResponse.data);

            } catch (error) {
                setErrorMessage("Error fetching roles or cooking groups.");
            }
        };

        fetchRoles();
    }, [extraObject.userId]);

    const isRoleAssigned = (roleId: string) => {
        return userRoles.some((role) => role.id === roleId);
    };

    const handleRoleChange = (role: Role) => {
        if (isRoleAssigned(role.id)) {
            setUserRoles(userRoles.filter((r) => r.id !== role.id));
        } else {
            setUserRoles([...userRoles, role]);
        }
    };

    const handleSave = async (e: React.MouseEvent<HTMLElement>) => {
        const dioezesanverantwortlicheRole = availableRoles.find(
            (role) => role.name === "Dioezesanverantwortliche"
        );
        const isDioezesanverantwortlicheAssigned = dioezesanverantwortlicheRole 
            && isRoleAssigned(dioezesanverantwortlicheRole.id);

        if (isDioezesanverantwortlicheAssigned && selectedCookingGroup === "00000000-0000-0000-0000-000000000000") {
            setErrorMessage("You must select a cooking group when assigning the Dioezesanverantwortliche role.");
            return;
        }
    
        try {
            await axios.post(`/Users/${extraObject.userId}/roles`, {
                roleIds: userRoles.map((role) => role.id),
                cookingGroupId: selectedCookingGroup === "" ? null: selectedCookingGroup,
            });
            dispatch(showNotification({ message: "Roles updated successfully!", status: 1 }));
            if(onConfirm) onConfirm();
            closeModal(e);
        } catch {
            setErrorMessage("Failed to save roles. Please try again.");
        }
    };

    return (
        <div>
            <h3 className="text-lg font-bold">Assign Roles</h3>
            <div className="mt-4 space-y-4">
                {availableRoles.map((role) => (
                    <div key={role.id} className="flex items-center">
                        <input
                            type="checkbox"
                            id={`role-${role.id}`}
                            className="checkbox checkbox-primary"
                            checked={isRoleAssigned(role.id)}
                            onChange={() => handleRoleChange(role)}
                        />
                        <label htmlFor={`role-${role.id}`} className="ml-2">
                            {role.name}
                        </label>
                        {role.name === "Dioezesanverantwortliche" && isRoleAssigned(role.id) && (
                            <select
                                className="select select-bordered ml-4"
                                value={selectedCookingGroup}
                                onChange={(e) => setSelectedCookingGroup(e.target.value)}
                            >
                                <option value="">Select Cooking Group</option>
                                {cookingGroups.map((group) => (
                                    <option key={group.id} value={group.id}>
                                        {group.name}
                                    </option>
                                ))}
                            </select>
                        )}
                    </div>
                ))}
            </div>
            <ErrorText styleClass="mt-4">{errorMessage}</ErrorText>
            <div className="modal-action">
                <button className="btn btn-ghost" onClick={closeModal}>
                    Cancel
                </button>
                <button className="btn btn-primary px-6" onClick={handleSave}>
                    Save
                </button>
            </div>
        </div>
    );
};

export default AssignRolesModalBody;
