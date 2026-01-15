import LoadingIndicator from "../components/Loading/LoadingIndicator"

const SuspenseContent: React.FC = () => {
    return(
        <div className="w-full h-full text-gray-300 dark:text-gray-200 bg-base-100">
            <LoadingIndicator />
        </div>
    )
}

export default SuspenseContent