export interface STTResponse {
    parsedText: string;
    success: boolean;
    error: string | null;
}