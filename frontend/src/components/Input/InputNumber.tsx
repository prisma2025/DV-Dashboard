import { useState } from "react";

interface InputTextProps {
    labelTitle: string;
    labelStyle?: string;
    containerStyle?: string;
    defaultValue: number;
    placeholder?: string;
    updateFormValue: ({ updateType, value }: { updateType: string; value: number }) => void;
    updateType:string;
    disabled?:boolean;
}

const InputNumber: React.FC<InputTextProps> = ({
    labelTitle,
    labelStyle = "",
    containerStyle = "",
    defaultValue,
    placeholder = "",
    updateFormValue,
    updateType,
    disabled = false,
}) => {
    const [value, setValue] = useState<number>(defaultValue);

    const updateInputValue = (val: number) => {
        setValue(val);
        updateFormValue({ updateType, value: val });
    };

    return (
        <div className={`form-control w-full ${containerStyle}`}>
            <label className="label">
                <span className={`label-text text-base-content ${labelStyle}`}>{labelTitle}</span>
            </label>
            <input
                type="number"
                value={value}
                placeholder={placeholder}
                onChange={(e) => updateInputValue(Number(e.target.value))}
                className="input input-bordered w-full"
                disabled={disabled}
            />
        </div>
    );
};

export default InputNumber;
