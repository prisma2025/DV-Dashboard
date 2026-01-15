export default interface ResetPasswordRequestDto{
    email:string;
    resetCode:string;
    newPassword:string;
    newPasswordRepeat:string;
}