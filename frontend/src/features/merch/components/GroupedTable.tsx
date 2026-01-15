import React, { useState } from "react";
import MerchOrderOverviewItem from "../../../types/Merch/MerchOrderOverviewItem";
import { ChevronDownIcon, ChevronRightIcon } from "@heroicons/react/24/outline";

type GroupedData = {
  articleName: string;
  totalOrders: number;
  variations: {
    [variationName: string]: {
      isPackage: boolean;
      totalOrders: number;
      breakdown: MerchOrderOverviewItem[];
    };
  };
};

const groupData = (data: MerchOrderOverviewItem[]): GroupedData[] => {
  const grouped: { [articleName: string]: GroupedData } = {};

  data.forEach((item) => {
    if (!grouped[item.articleName]) {
      grouped[item.articleName] = {
        articleName: item.articleName,
        totalOrders: 0,
        variations: {},
      };
    }
    grouped[item.articleName].totalOrders += item.orderCount;

    const variationKey = item.variationName ?? "N/A";
    if (!grouped[item.articleName].variations[variationKey]) {
      grouped[item.articleName].variations[variationKey] = {
        isPackage: item.belongsToPackage,
        totalOrders: 0,
        breakdown: [],
      };
    }

    grouped[item.articleName].variations[variationKey].totalOrders +=
      item.orderCount;
    grouped[item.articleName].variations[variationKey].breakdown.push(item);
  });

  return Object.values(grouped);
};

const GroupedTable: React.FC<{ data: MerchOrderOverviewItem[] }> = ({ data }) => {
  const [expandedRows, setExpandedRows] = useState<{ [key: string]: boolean }>(
    {}
  );
  const [expandedBreakdowns, setExpandedBreakdowns] = useState<{
    [key: string]: boolean;
  }>({});

  const groupedData = groupData(data);

  const toggleRow = (articleName: string) => {
    setExpandedRows((prev) => ({
      ...prev,
      [articleName]: !prev[articleName],
    }));
  };

  const toggleBreakdown = (variationKey: string) => {
    setExpandedBreakdowns((prev) => ({
      ...prev,
      [variationKey]: !prev[variationKey],
    }));
  };

  return (
    <div className="overflow-x-auto">
      <table className="min-w-full border-collapse border border-gray-200 shadow-md">
        <thead>
          <tr className="">
            <th className="border border-gray-300 px-4 py-2 text-left">Article</th>
            <th className="border border-gray-300 px-4 py-2 text-center">Order Count</th>
          </tr>
        </thead>
        <tbody>
          {groupedData.map((group, idx) => (
            <React.Fragment key={idx}>
              {/* Collapsible Article Row */}
              <tr
                className="cursor-pointer"
                onClick={() => toggleRow(group.articleName)}
              >
                <td className="border border-gray-300 border-collapse px-4 py-2 font-bold flex items-center">
                  {/* Heroicon indicating expand/collapse */}
                  {expandedRows[group.articleName] ? (
                    <ChevronDownIcon className="h-5 w-5 mr-2 text-gray-600" />
                  ) : (
                    <ChevronRightIcon className="h-5 w-5 mr-2 text-gray-600" />
                  )}
                  {group.articleName}
                </td>
                <td className="border border-gray-300 border-collapse px-4 py-2 font-bold text-center">
                  {group.totalOrders}
                </td>
              </tr>

              {/* Expanded Rows */}
              {expandedRows[group.articleName] &&
                Object.entries(group.variations).map(([variationName, variation], vIdx) => (
                  <React.Fragment key={vIdx}>
                    {/* Collapsible Variation Row */}
                    <tr
                      className="cursor-pointer"
                      onClick={() =>
                        toggleBreakdown(`${group.articleName}-${variationName}`)
                      }
                    >
                      <td className="border border-gray-300 px-4 py-2 pl-6 font-semibold flex items-center">
                        {/* Heroicon indicating expand/collapse */}
                        {expandedBreakdowns[`${group.articleName}-${variationName}`] ? (
                          <ChevronDownIcon className="h-4 w-4 mr-2 text-gray-600" />
                        ) : (
                          <ChevronRightIcon className="h-4 w-4 mr-2 text-gray-600" />
                        )}
                        {variationName}
                      </td>
                      <td className="border border-gray-300 px-4 py-2 font-semibold text-center">
                        {variation.totalOrders}
                      </td>
                    </tr>

                    {/* Breakdown Rows */}
                    {expandedBreakdowns[`${group.articleName}-${variationName}`] &&
                      variation.breakdown.map((item, iIdx) => (
                        <tr key={iIdx} className="text-gray-600">
                          <td className="border border-gray-300 px-4 py-2 pl-10">
                            {item.belongsToPackage
                              ? "Aus Paketen"
                              : "Direkt Bestellt"}
                          </td>
                          <td className="border border-gray-300 px-4 py-2 text-center">
                            {item.orderCount}
                          </td>
                        </tr>
                      ))}
                  </React.Fragment>
                ))}
            </React.Fragment>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default GroupedTable;
