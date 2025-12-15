

// Function that handles button click calling both logo display and background color change
function handleTeamButtonClick(button, teamLogoId) {
    showSelectedTeamLogo(button, teamLogoId);
    changeBackgroundColor(button, teamLogoId);
    updateFavorite();
}

// Function to change background and text colors based on selected team
function changeBackgroundColor(button, teamLogoId) {
    const teamColors = {
        // MLB
        yankeesLogo: ['#1C2841', '#FFFFFF', '#FFFFFF', '#000000'],
        metsLogo: ['#FF6A00', '#3160F0FF', '#FFFFFF', '#000000'],
        // NBA
        knicksLogo: ['#F76B30', '#3160F0FF', '#FFFFFF', '#000000'],
        netsLogo: ['#000000', '#FFFFFF', '#FFFFFF', '#000000'],
        // NFL
        giantsLogo: ['#0d5cb6ff', '#A71930', '#FFFFFF', '#000000'],
        jetsLogo: ['#2C8C4D', '#FFFFFF', '#FFFFFF', '#000000'],
        billsLogo: ['#003DA5', '#A71930', '#FFFFFF', '#000000'],
        // NHL
        rangersLogo: ['#003DA5', '#A71930', '#FFFFFF', '#000000'],
        islandersLogo: ['#F76B30', "#3160F0FF", '#FFFFFF', '#000000'],
        devilsLogo: ['#A50034', '#000000', '#FFFFFF', '#FFFFFF'],
        sabresLogo: ['#003DA5', '#FFBE0C', '#FFFFFF', '#000000']
    };
    const sportBox = button.closest('.box');
    const sportHeader = sportBox.querySelector('.sport-header');
    const newColor = teamColors[teamLogoId];
    if (newColor) {
        sportBox.style.backgroundColor = newColor[0];
        sportHeader.style.backgroundColor = newColor[1];
        sportBox.style.color = newColor[2];
        sportHeader.style.color = newColor[3];
    }
} 

// Function to show the selected team logo and hide others
function showSelectedTeamLogo(button, teamLogoId) {
    // Hide all team logos for the selected sport
    const selectedButton = button; 
    const sportBox = selectedButton.closest('.box');
    sportBox.querySelectorAll('.selected-team').forEach(logo => {
        logo.style.display = 'none';
    });
    // Show the logo corresponding to the clicked button
    const teamLogo = sportBox.querySelector(`#${teamLogoId}`);
    if (teamLogo) {
        teamLogo.style.display = 'block';
    }
}

// Function to display message based on favorite sport
function handleFavoriteSport(radioButton) {
    const favoriteSport = radioButton.value;
    const messageDiv = document.getElementById('favorite-sport-message-container');
    var message = '';
    var favoriteSportMessage = '';
    var selectedTeam = '';
    if (favoriteSport === 'Baseball') {
        favoriteSportMessage = 'Baseball';
        const baseballDiv = document.getElementById('mlb');
        selectedTeam = getSelectedTeam(baseballDiv);
    }
    else if (favoriteSport === 'Basketball') {
        favoriteSportMessage = 'Basketball';
        const basketballDiv = document.getElementById('nba');
        selectedTeam = getSelectedTeam(basketballDiv);
    }
    else if (favoriteSport === 'Football') {
        favoriteSportMessage = 'Football';
        const footballDiv = document.getElementById('nfl');
        selectedTeam = getSelectedTeam(footballDiv);
    }
    else {
        favoriteSportMessage = 'Hockey';
        const hockeyDiv = document.getElementById('nhl');
        selectedTeam = getSelectedTeam(hockeyDiv);
    }
    if (!selectedTeam || selectedTeam === '') {
        message = 'Your favorite sport is ' + favoriteSportMessage + ', but you do not seem to have selected a favorite team.';
    }
    else {
        message = 'Your favorite sport is ' + favoriteSportMessage + ', and your favorite team is the ' + selectedTeam + '.';
    }
    messageDiv.innerText = message;
}

// Helper function to get the slected team name in a given sport div when favorite sport is updated
function getSelectedTeam(sportDiv) {
    const allLogosDivs = sportDiv.querySelectorAll('.selected-team');
    // Identify which of the logos is being displayed currently (which has display: block)
    for (const logoDiv of allLogosDivs) {
        const logo = logoDiv.querySelector('img');
        if (logoDiv.style.display === 'block' && logo) {
            return logo.id;
        }
    }
    return '';
}

// Function to update favorite sport message if user selects a different team
function updateFavorite() {
    const radioButtons = document.getElementsByName('favorite-sport');
    // Check if the radio buttons are all unclicked, in which case no update necessary
    if (allUnclicked(radioButtons)) {
        return;
    }
    // Otherwise, identify which radio button clicked
    for (const radioButton of radioButtons) {
        // Call the handleFavoriteSport to update the message for that sport
        if (radioButton.checked) {
            handleFavoriteSport(radioButton);
            break;
        }
    }
}

// Helper function to check if all radio buttons are unclicked
function allUnclicked(radioButtons) {
    for (const radioButton of radioButtons) {
        if (radioButton.checked) {
            return false;
        }
    }
    return true;
}
