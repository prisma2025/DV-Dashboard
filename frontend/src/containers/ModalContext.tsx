import React, { createContext, ReactNode, useContext, useState } from "react";

interface ModalContextType {
    onConfirm: (() => void) | null;
    setOnConfirm: (callback: (() => void) | null) => void;
}

const ModalContext = createContext<ModalContextType | undefined>(undefined);

export const ModalProvider: React.FC<{children:ReactNode}> = ({ children }: {children: ReactNode}) => {
    const [onConfirm, setOnConfirm] = useState<(() => void) | null>(null);

    return (
        <ModalContext.Provider value={{ onConfirm, setOnConfirm }}>
            {children}
        </ModalContext.Provider>
    );
};

export const useModalContext = () => {
    const context = useContext(ModalContext);
    if (!context) {
        throw new Error("useModalContext must be used within a ModalProvider");
    }
    return context;
};
