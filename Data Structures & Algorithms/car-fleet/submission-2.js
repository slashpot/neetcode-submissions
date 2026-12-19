class Solution {
    /**
     * @param {number} target
     * @param {number[]} position
     * @param {number[]} speed
     * @return {number}
     */
    carFleet(target, position, speed) {
        const data = position.map((val, index) => [val, speed[index]]);
        data.sort((a, b) => b[0] - a[0]);

        let fleets = 0;
        let maxTime = 0;

        for (let i = 0; i < data.length; i++) {
            const time = (target - data[i][0]) / data[i][1];
            if (time > maxTime) {
                fleets++;
                maxTime = time;
            }
        }

        return fleets;
    }
}