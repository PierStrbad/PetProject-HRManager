export interface CandidateModel{
    firstName: string;
    lastName: string;
    email: string;
    date_of_birth: string;
    occupation: string;
    employment: string;
    level_of_education: string;
    educationInstitution: string;
}

export interface CreateCandidateInfo{
    candidate: {
        firstName: string;
        lastName: string;
        email: string;
        date_of_birth: string;
        occupation: string;
        employment: string;
        level_of_education: string;
        educationInstitution: string;
    };
    filetypes: String[];
    folderpath: string;
}