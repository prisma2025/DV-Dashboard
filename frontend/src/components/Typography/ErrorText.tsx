
interface ErrorTextProps {
    styleClass:string, 
    children:React.ReactNode
}

const ErrorText:React.FC<ErrorTextProps> = ({styleClass, children}: ErrorTextProps) => {
    return(
        <p className={`text-center  text-error ${styleClass}`}>{children}</p>
    )
}

export default ErrorText