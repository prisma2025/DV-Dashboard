import { useEffect, useState } from "react";
import { useDispatch } from "react-redux";
import TitleCard from "../../components/Cards/TitleCard";
import { openModal } from "../common/modalSlice";
import { CONFIRMATION_MODAL_CLOSE_TYPES, MODAL_BODY_TYPES } from "../../utils/globalConstantUtil";
import { AppDispatch } from "../../app/store";
import Diozese from "../../types/Dioezesanverband/Diozese";
import axios, { AxiosError, AxiosResponse } from "axios";
import { EllipsisVerticalIcon, TrashIcon, PencilSquareIcon, ArrowPathIcon } from "@heroicons/react/24/outline";
import { useModalContext } from "../../containers/ModalContext";

const TopSideButtons:  React.FC<{ refreshData: () => void }> = ({ refreshData }) => {
    const dispatch = useDispatch<AppDispatch>();

    const openAddNewDvModal = () => {
        dispatch(openModal({ title: "Neuen Dv hinzufügen", bodyType: MODAL_BODY_TYPES.DV_ADD_NEW }));
    };

    return (
        <div className="inline-block float-right">
            <button className="btn btn-sm normal-case btn-neutral mr-4" onClick={refreshData}>
                <ArrowPathIcon className="w-4 mr-2" />
                Refresh Data
            </button>
            <button className="btn px-6 btn-sm normal-case btn-primary" onClick={openAddNewDvModal}>
                Add New
            </button>
        </div>
    );
};

const Dvs: React.FC = () => {
    const dispatch = useDispatch<AppDispatch>();
    const [dvs, setDvs] = useState<Diozese[]>([]);
    const [contextMenuVisible, setContextMenuVisible] = useState<number | null>(null);
    const [timestamp, setTimestamp] = useState<string>(new Date().toISOString());
    const { setOnConfirm } = useModalContext();

    useEffect(() => {
        axios
            .get("/Dvs")
            .then((res: AxiosResponse<Diozese[]>) => {
                setDvs(res.data);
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

    const deleteCurrentDv = (index: number) => {
        dispatch(
            openModal({
                title: "Confirmation",
                bodyType: MODAL_BODY_TYPES.CONFIRMATION,
                extraObject: {
                    message: `Are you sure you want to delete this Dv?`,
                    type: CONFIRMATION_MODAL_CLOSE_TYPES.DV_DELETE,
                    index,
                },
            })
        );
    };

    const editCurrentDv = (dv: Diozese) => {
        dispatch(
            openModal({
                title: "Edit Dv",
                bodyType: MODAL_BODY_TYPES.DV_EDIT,
                extraObject: dv,
            })
        );
    };

    return (
        <>
            <TitleCard title="Diözesanverbände" topMargin="mt-2" TopSideButtons={<TopSideButtons refreshData={refreshData} />}>
                <div className="overflow-x-auto w-full">
                    <table className="table w-full mb-20">
                        <thead>
                            <tr>
                                <th>Id</th>
                                <th>Name</th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody>
                            {dvs.map((d, k) => (
                                <tr key={k}>
                                    <td>{d.id}</td>
                                    <td>{d.name}</td>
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
                                                        editCurrentDv(d);
                                                    }}
                                                >
                                                     <PencilSquareIcon className="w-5" />
                                                    Edit
                                                </button>
                                                <button
                                                    className="btn btn-ghost w-full text-left"
                                                    onClick={() => {
                                                        setContextMenuVisible(null);
                                                        deleteCurrentDv(d.id);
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

export default Dvs;
