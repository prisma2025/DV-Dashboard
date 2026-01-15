import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { openModal } from "../common/modalSlice";
import { CONFIRMATION_MODAL_CLOSE_TYPES, MODAL_BODY_TYPES } from "../../utils/globalConstantUtil";
import { AppDispatch } from "../../app/store";
import axios, { AxiosError, AxiosResponse } from "axios";
import { EllipsisVerticalIcon, TrashIcon, PencilSquareIcon, CheckIcon, XMarkIcon, UserIcon, EnvelopeIcon, ArrowPathIcon } from "@heroicons/react/24/outline";
import { useModalContext } from "../../containers/ModalContext";
import User from "../../types/User/User";
import AssignRolesDto from "../../types/User/AssignRolesDto";

const TopSideButtons: React.FC<{ refreshData: () => void }> = ({ refreshData }) => {
    const dispatch = useDispatch<AppDispatch>();

    const openAddNewUserModal = () => {
        dispatch(openModal({ title: "Neuen User hinzufügen", bodyType: MODAL_BODY_TYPES.USER_ADD_NEW }));
    };

    return (
        <div className="inline-block float-right">
            <button className="btn btn-sm normal-case btn-neutral mr-4" onClick={refreshData}>
                <ArrowPathIcon className="w-4 mr-2" />
                Refresh Data
            </button>
            <button className="btn px-6 btn-sm normal-case btn-primary" onClick={openAddNewUserModal}>
                Add New
            </button>
        </div>
    );
};

const Users: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [users, setUsers] = useState<User[]>([]);
    const [contextMenuVisible, setContextMenuVisible] = useState<number | null>(null);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());
    const { setOnConfirm } = useModalContext();

    const refreshData = () => {
        setTimestamp(new Date().toISOString());
    };

    useEffect(() => {
        setOnConfirm(() => refreshData);
    }, [setOnConfirm]);

    useEffect(() => {
        axios
            .get("/Users")
            .then((res: AxiosResponse<User[]>) => {
                setUsers(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, [timestamp]);

    const deleteCurrentUser = (index: string) => {
        dispatch(
            openModal({
                title: "Confirmation",
                bodyType: MODAL_BODY_TYPES.CONFIRMATION,
                extraObject: {
                    message: `Are you sure you want to delete this User?`,
                    type: CONFIRMATION_MODAL_CLOSE_TYPES.USER_DELETE,
                    index,
                },
            })
        );
    };

    const resendInvitationMail = (index: string) => {
        dispatch(
            openModal({
                title: "Confirmation",
                bodyType: MODAL_BODY_TYPES.CONFIRMATION,
                extraObject: {
                    message: `Are you sure you want to resend the invitation mail to this User?`,
                    type: CONFIRMATION_MODAL_CLOSE_TYPES.USER_RESEND_INVITATION,
                    index,
                },
            })
        );
    };

    const editCurrentUser = (user: User) => {
        dispatch(
            openModal({
                title: "Edit User",
                bodyType: MODAL_BODY_TYPES.USER_EDIT,
                extraObject: user,
            })
        );
    };
    
    const rolesForCurrentUser = (user: User) => {
        var assignRolesDto:AssignRolesDto = {
            selectedCookingGroupId: user.cookingGroupId,
            userId: user.id
        }
        dispatch(
            openModal({
                title: "Assign Roles to User",
                bodyType: MODAL_BODY_TYPES.USER_ROLES,
                extraObject: assignRolesDto,
            })
        );
    };

    return (
        <>
            <TitleCard title="User" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} />}>
                <div className="overflow-x-auto w-full">
                    <table className="table w-full mb-28">
                        <thead>
                            <tr>
                                <th>Name</th>
                                <th>E-Mail</th>
                                <th>Bestätigt</th>
                                <th>Kochgruppe</th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody>
                            {users.map((u, k) => (
                                <tr key={k}>
                                    <td>{u.name}</td>
                                    <td>{u.email}</td>
                                    <td>{u.emailConfirmed ? <div className="badge badge-success gap-2"><CheckIcon className="w-5" /></div> : <div className="badge badge-error gap-2"><XMarkIcon className="w-5" /></div>}</td>
                                    <td>{u.cookingGroupName}</td>
                                    <td className="relative">
                                        <button
                                            className="btn btn-square btn-ghost"
                                            onClick={() =>
                                                setContextMenuVisible(contextMenuVisible === k ? null : k)
                                            }
                                        >
                                            <EllipsisVerticalIcon className="w-5" />
                                        </button>

                                        {contextMenuVisible === k && (
                                            <div className="absolute bg-base-100 left-20 top-5 z-50 border rounded shadow-md text-left w-40">
                                                {!u.emailConfirmed && (
                                                    <button
                                                        className="btn btn-ghost w-full text-left"
                                                        onClick={() => {
                                                            setContextMenuVisible(null);
                                                            resendInvitationMail(u.id);
                                                        }}
                                                    >
                                                        <EnvelopeIcon className="w-5" />
                                                        Resend Invitation
                                                    </button>
                                                )}
                                                <button
                                                    className="btn btn-ghost w-full text-left"
                                                    onClick={() => {
                                                        setContextMenuVisible(null);
                                                        rolesForCurrentUser(u);
                                                    }}
                                                >
                                                    <UserIcon className="w-5" />
                                                    Rollen
                                                </button>
                                                <button
                                                    className="btn btn-ghost w-full text-left"
                                                    onClick={() => {
                                                        setContextMenuVisible(null);
                                                        editCurrentUser(u);
                                                    }}
                                                >
                                                     <PencilSquareIcon className="w-5" />
                                                    Edit
                                                </button>
                                                <button
                                                    className="btn btn-ghost w-full text-left"
                                                    onClick={() => {
                                                        setContextMenuVisible(null);
                                                        deleteCurrentUser(u.id);
                                                    }}
                                                >
                                                     <TrashIcon className="w-5" />
                                                    Delete
                                                </button>
                                            </div>
                                        )}
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            </TitleCard>
        </>
    );
};

export default Users;
