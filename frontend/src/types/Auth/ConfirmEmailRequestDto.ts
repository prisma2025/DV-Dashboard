export default interface ConfirmEmailRequestDto{
    email:string,
    token:string,
    password:string,
    passwordRepeat:string,
}