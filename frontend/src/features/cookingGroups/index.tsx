import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { openModal } from "../common/modalSlice";
import { CONFIRMATION_MODAL_CLOSE_TYPES, MODAL_BODY_TYPES } from "../../utils/globalConstantUtil";
import { AppDispatch } from "../../app/store";
import axios, { AxiosError, AxiosResponse } from "axios";
import { EllipsisVerticalIcon, TrashIcon, PencilSquareIcon, ArrowPathIcon } from "@heroicons/react/24/outline";
import { useModalContext } from "../../containers/ModalContext";
import CookingGroup from "../../types/CookingGroups/CookingGroup";
import Bar from "../../types/Bars/Bar";

const TopSideButtons:  React.FC<{ refreshData: () => void }> = ({ refreshData }) => {
    const dispatch = useDispatch<AppDispatch>();

    const openAddNewCookingGroupModal = () => {
        dispatch(openModal({ title: "Neue Kochgruppe hinzufügen", bodyType: MODAL_BODY_TYPES.COOKING_GROUP_ADD_NEW }));
    };

    return (
        <div className="inline-block float-right">
            <button className="btn btn-sm normal-case btn-neutral mr-4" onClick={refreshData}>
                <ArrowPathIcon className="w-4 mr-2" />
                Refresh Data
            </button>
            <button className="btn px-6 btn-sm normal-case btn-primary" onClick={openAddNewCookingGroupModal}>
                Add New
            </button>
        </div>
    );
};

const CookingGroups: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [cookingGroups, setCookingGroups] = useState<CookingGroup[]>([]);
    const [bars, setBars] = useState<Bar[]>([]);
    const [contextMenuVisible, setContextMenuVisible] = useState<number | null>(null);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());
    const { setOnConfirm } = useModalContext();

    useEffect(() => {
        axios
            .get("/CookingGroups")
            .then((res: AxiosResponse<CookingGroup[]>) => {
                setCookingGroups(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
        axios
            .get("/Bars")
            .then((res: AxiosResponse<Bar[]>) => {
                setBars(res.data);
            })
            .catch((err: AxiosError) => {
                console.error(err.message);
            });
    }, [dispatch, timestamp]);
    
    const refreshData = () => {
        setTimestamp(new Date().toISOString());
    };

    useEffect(() => {
        setOnConfirm(() => refreshData);
    }, [setOnConfirm]);

    const deleteCurrentCookingGroup = (id: string) => {
        dispatch(
            openModal({
                title: "Confirmation",
                bodyType: MODAL_BODY_TYPES.CONFIRMATION,
                extraObject: {
                    message: `Are you sure you want to delete this Cooking Group?`,
                    type: CONFIRMATION_MODAL_CLOSE_TYPES.COOKING_GROUP_DELETE,
                    index: id,
                },
            })
        );
    };

    const editCurrentCookingGroup = (cookingGroup: CookingGroup) => {
        dispatch(
            openModal({
                title: "Edit Cooking Group",
                bodyType: MODAL_BODY_TYPES.COOKING_GROUP_EDIT,
                extraObject: cookingGroup,
            })
        );
    };

    return (
        <>
            <TitleCard title="Kochgruppen" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} />}>
                <div className="overflow-x-auto w-full">
                    <table className="table w-full mb-20">
                        <thead>
                            <tr>
                                <th>Name</th>
                                <th>Beschreibung</th>
                                <th>Dvs</th>
                                <th>Bars</th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody>
                            {cookingGroups.map((cg, k) => (
                                <tr key={k}>
                                    <td>{cg.name}</td>
                                    <td>{cg.description}</td>
                                    <td>{cg.dioezesanverbands.map((dv) => dv.name.replace(/\d{2}\/\d{2}\/\d{2} - /g, "")).join(", ")}</td>
                                    <td>{cg.barIds?.map(bar => bars.find(b => b.id === bar)?.name).join(", ")}</td>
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
                                            <div className="absolute bg-base-100 left-20 top-5 z-50 border rounded shadow-md text-left w-32">
                                                <button
                                                    className="btn btn-ghost w-full text-left"
                                                    onClick={() => {
                                                        setContextMenuVisible(null);
                                                        editCurrentCookingGroup(cg);
                                                    }}
                                                >
                                                     <PencilSquareIcon className="w-5" />
                                                    Edit
                                                </button>
                                                <button
                                                    className="btn btn-ghost w-full text-left"
                                                    onClick={() => {
                                                        setContextMenuVisible(null);
                                                        deleteCurrentCookingGroup(cg.id);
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

export default CookingGroups;
