import React from "react";

interface MultiSelectProps {
  options: { id: number; name: string }[];
  selectedValues: number[];
  onChange: (selectedIds: number[]) => void;
  label: string;
}

const MultiSelect: React.FC<MultiSelectProps> = ({
  options,
  selectedValues,
  onChange,
  label,
}: MultiSelectProps) => {
  const handleSelectionChange = (event: React.ChangeEvent<HTMLSelectElement>) => {
    const selectedOptions = Array.from(
      event.target.selectedOptions,
      (option) => Number(option.value)
    );
    onChange(selectedOptions);
  };

  return (
    <div className="mt-4">
      <label className="block mb-2 font-bold text-sm">{label}</label>
      <select
        multiple
        value={selectedValues.map(String)}
        onChange={handleSelectionChange}
        className="w-full p-2 border border-gray-300 rounded-lg bg-white focus:outline-none focus:ring-2 focus:ring-blue-500 dark:bg-neutral-900 dark:border-neutral-700 dark:text-neutral-400"
      >
        {options.map((option) => (
          <option key={option.id} value={option.id}>
            {option.name}
          </option>
        ))}
      </select>
      <div className="mt-2 text-sm text-gray-600">
        {selectedValues.length > 0
          ? `Selected: ${options
              .filter((option) => selectedValues.includes(option.id))
              .map((option) => option.name)
              .join(", ")}`
          : "No options selected"}
      </div>
    </div>
  );
};

export default MultiSelect;
