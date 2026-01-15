interface SubtitleProps{
    styleClass:string, 
    children:React.ReactNode
}

const Subtitle: React.FC<SubtitleProps> = ({styleClass, children}: SubtitleProps) => {
    return(
        <div className={`text-xl font-semibold ${styleClass}`}>{children}</div>
    )
}

export default Subtitle