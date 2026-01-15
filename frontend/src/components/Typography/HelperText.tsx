interface HelperTextProps{
    styleClass: string,
    children: React.ReactNode
}

const HelperText: React.FC<HelperTextProps> = ({styleClass, children}: HelperTextProps) => {
    return(
        <div className={`text-slate-400 ${styleClass}`}>{children}</div>
    )
}

export default HelperText